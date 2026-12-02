namespace api.Dtos
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;

        public DateTime Expira { get; set; }

        public UsuarioResponse Usuario { get; set; } = new UsuarioResponse();
    }
}
