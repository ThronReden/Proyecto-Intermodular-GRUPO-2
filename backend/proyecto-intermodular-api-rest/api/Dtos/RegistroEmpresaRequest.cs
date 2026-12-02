using System.ComponentModel.DataAnnotations;

namespace api.Dtos
{
    public class RegistroEmpresaRequest
    {
        [Required, MinLength(2), MaxLength(50)]
        public string Nombre { get; set; } = "";

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [Required, Phone, MaxLength(20)]
        public string Telefono { get; set; } = "";

        [Required, MaxLength(72), ContrasenaSegura]
        public string Contrasena { get; set; } = "";

        [Required, Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContrasena { get; set; } = "";
    }
}