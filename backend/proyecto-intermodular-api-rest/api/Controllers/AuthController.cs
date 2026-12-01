using api.Constants;
using api.Data;
using api.Dtos;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly FeriaContext _db;
        public AuthController(FeriaContext db) => _db = db;

        [HttpPost("registro/visitante")]
        public async Task<IActionResult> RegistroVisitante(RegistroVisitanteRequest request)
        {
            // 409 si el email ya existe
            if(await _db.Usuarios.AnyAsync(u => u.Email == request.Email))
            {
                return Conflict(new { message = "Ya existe un usuario con ese email" });
            }
            // Creamos el Usuario con la contraseña hasheada y su Visitante asociado
            var usuario = new Usuario
            {
                Nombre = request.Nombre.Trim(),
                Email = request.Email,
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
    }
}
