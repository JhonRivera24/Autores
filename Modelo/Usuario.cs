using Tienda.Microservicios.Autor.Api.Modelo;

namespace Tienda.Microservicios.Autor.Modelo
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public DateTime FechaCreacion { get; set; }

        public RefreshToken RefreshToken { get; set; }
    }
}