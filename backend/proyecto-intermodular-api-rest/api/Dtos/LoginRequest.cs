using System.ComponentModel.DataAnnotations;

namespace api.Dtos
{
    public class LoginRequest
    {
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [Required, MaxLength(72)]
        public string Contrasena { get; set; } = "";
    }
}
