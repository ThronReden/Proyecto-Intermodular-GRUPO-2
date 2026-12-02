using api.Constants;
using api.Data;
using api.Dtos;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        // Un hash falso para protegernos de ataques de timing
        private static readonly string HashFalso = BCrypt.Net.BCrypt.HashPassword("hash-falso-no-usar");

        // Atributos de la clase
        private readonly FeriaContext _db;
        private readonly JwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(FeriaContext db, JwtService jwtService, ILogger<AuthController> logger){
            _db = db;
            _jwtService = jwtService;
            _logger = logger;
        }

        /// <summary>
        /// Registra un usuario visitante nuevo a partir de una peticion, solo si es valida.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("registro/visitante")]
        public async Task<IActionResult> RegistroVisitante(RegistroVisitanteRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            // 409 si el email ya existe
            if (await _db.Usuarios.AnyAsync(u => u.Email == email))
            {
                return Conflict(new { message = "Ya existe un usuario con ese email" });
            }
            // Creamos el Usuario con la contraseña hasheada y su Visitante asociado
            var usuario = new Usuario
            {
                Nombre = request.Nombre.Trim(),
                Email = email,
                Contrasena = BCrypt.Net.BCrypt.HashPassword(request.Contrasena),
                Visitante = new Visitante { Apellidos = request.Apellidos.Trim() }
            };
            _db.Usuarios.Add(usuario);
            // Guardamos los cambios y nos protejemos de la condición de carrera
            // (otra petición pudo crear un usuario con el mismo email entre la comprobación y el guardado)
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Ya existe un usuario con ese email" });
            }
            // Devolvemos 201 con los datos publicos del usuario creado
            return StatusCode(StatusCodes.Status201Created, new UsuarioResponse
            {
                Id = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = Roles.Visitante
            });
        }

        /// <summary>
        /// Registra un usuario empresa nuevo a partir de una peticion, solo si es valida.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("registro/empresa")]
        public async Task<IActionResult> RegistroEmpresa(RegistroEmpresaRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            // 409 si el email ya existe
            if (await _db.Usuarios.AnyAsync(u => u.Email == email))
            {
                return Conflict(new { message = "Ya existe un usuario con ese email" });
            }
            // Creamos el Usuario con la contraseña hasheada y su Empresa asociada
            var usuario = new Usuario
            {
                Nombre = request.Nombre.Trim(),
                Email = email,
                Contrasena = BCrypt.Net.BCrypt.HashPassword(request.Contrasena),
                Empresa = new Empresa 
                { 
                    Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim() 
                }
            };
            _db.Usuarios.Add(usuario);
            // Guardamos los cambios y nos protejemos de la condición de carrera
            // (otra petición pudo crear un usuario con el mismo email entre la comprobación y el guardado)
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Ya existe un usuario con ese email" });
            }
            // Devolvemos 201 con los datos publicos del usuario creado
            return StatusCode(StatusCodes.Status201Created, new UsuarioResponse
            {
                Id = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = Roles.Empresa
            });
        }

        /// <summary>
        /// Valida una peticion de inicio de sesion y le asigna un JWT si las credenciales son correctas.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            // Comprobamos si el usuario existe
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
            // Usamos un hash falso si el usuario no existe para protegernos de ataques de timing
            var hash = usuario?.Contrasena ?? HashFalso;
            // Verificamos la contraseña contra el hash
            var ok = BCrypt.Net.BCrypt.Verify(request.Contrasena, hash);
            // Si el usuario no existe o la contraseña es incorrecta, devolvemos 401
            if (usuario == null || !ok) return Unauthorized(new { message = "Credenciales incorrectas" });
            // Calculamos el rol del usuario
            var rol = await CalcularRolAsync(usuario.IdUsuario);
            if (rol == null)
            {
                _logger.LogWarning(
                    "El usuario {IdUsuario} se autenticó correctamente pero no tiene rol (no está en ninguna tabla de rol)",
                    usuario.IdUsuario);

                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Usuario sin rol asignado, contacte con el administrador" });
            }
            // Si las credenciales son válidas, devolvemos 200 con un LoginResponse
            var (token, expira) = _jwtService.Generar(usuario.IdUsuario, rol);
            return Ok(new LoginResponse
            {
                Token = token,
                Expira = expira,
                Usuario = new UsuarioResponse
                {
                    Id = usuario.IdUsuario,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email,
                    Rol = rol
                }
            });
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            // El id viaja en el token (claim NameIdentifier)
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
                return Unauthorized();

            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario == null) return Unauthorized(new { message = "Credenciales incorrectas" }); // El usuario se borró tras emitir el token

            var rol = await CalcularRolAsync(id);
            if (rol == null)
            {
                _logger.LogWarning(
                    "El usuario {IdUsuario} se autenticó correctamente pero no tiene rol (no está en ninguna tabla de rol)",
                    usuario.IdUsuario);

                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Usuario sin rol asignado, contacte con el administrador" });
            }

            return Ok(new UsuarioResponse { Id = id, Nombre = usuario.Nombre, Email = usuario.Email, Rol = rol });
        }

        /// <summary>
        /// Calcula el rol de un usuario a partir de su ID.
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
        private async Task<string?> CalcularRolAsync(int idUsuario)
        {
            // Comprobamos si el usuario es Administrador (si existe un Administrador con ese UsuarioId)
            if (await _db.Administradores.AnyAsync(a => a.UsuarioId == idUsuario)) return Roles.Administrador;
            // Comprobamos si el usuario es Jurado (si existe un Jurado con ese UsuarioId)
            if (await _db.Jurados.AnyAsync(j => j.Visitante.UsuarioId == idUsuario)) return Roles.Jurado;
            // Comprobamos si el usuario es Empresa (si existe una Empresa con ese UsuarioId)
            if (await _db.Empresas.AnyAsync(e => e.UsuarioId == idUsuario)) return Roles.Empresa;
            // Comprobamos si el usuario es Visitante (si existe un Visitante con ese UsuarioId)
            if (await _db.Visitantes.AnyAsync(v => v.UsuarioId == idUsuario)) return Roles.Visitante;
            return null;   // usuario sin rol, DATO INCONSISTENTE, no debería ocurrir
        }
    }
}
