using Tienda.Microservicios.Autor.Api.Modelo;
using AutoMapper;

namespace Tienda.Microservicios.Autor.Api.Aplication
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<AutorLibro, AutorDto>();
        }
    }
}
