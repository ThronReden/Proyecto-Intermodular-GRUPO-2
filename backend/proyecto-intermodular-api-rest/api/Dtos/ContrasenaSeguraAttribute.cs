using System.ComponentModel.DataAnnotations;

namespace api.Dtos
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ContrasenaSeguraAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var pass = value as string;
            if (string.IsNullOrEmpty(pass)) return ValidationResult.Success; // responsabilidad de [Required]

            var errores = new List<string>();
            if (pass.Length < 8) errores.Add("Mínimo 8 caracteres");
            if (!pass.Any(char.IsUpper)) errores.Add("Falta una mayúscula");
            if (!pass.Any(char.IsLower)) errores.Add("Falta una minúscula");
            if (!pass.Any(char.IsDigit)) errores.Add("Falta un número");

            return errores.Count == 0
                ? ValidationResult.Success
                : new ValidationResult(string.Join(". ", errores), new[] { context.MemberName! });
        }
    }
}