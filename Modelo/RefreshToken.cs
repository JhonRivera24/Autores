using Tienda.Microservicios.Autor.Modelo;

namespace Tienda.Microservicios.Autor.Api.Modelo
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Relación con el usuario
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}