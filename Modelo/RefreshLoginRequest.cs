namespace Tienda.Microservicios.Autor.Api.Modelo
{
    public class RefreshLoginRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
        public string RefreshToken { get; set; }
    }
}