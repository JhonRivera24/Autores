using AutoMapper;
using MediatR;
using Tienda.Microservicios.Autor.Api.Modelo;
using Tienda.Microservicios.Autor.Api.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Tienda.Microservicios.Autor.Api.Aplication
{
    public class ConsultarNombre
    {
        public class AutorUnico : IRequest<AutorDto>
        {
            public string NombreAutor { get; set; }
        }

        public class Manejador : IRequestHandler<AutorUnico, AutorDto>
        {
            private readonly ContextoAutor _context;
            private readonly IMapper _mapper;

            public Manejador(ContextoAutor context, IMapper mapper)
            {
                this._context = context;
                this._mapper = mapper;
            }

            public async Task<AutorDto> Handle(AutorUnico request, CancellationToken cancellationToken)
            {
                var autor = await _context.AutorLibros
                    .Where(p => p.Nombre == request.NombreAutor)
                    .FirstOrDefaultAsync();

                if (autor == null)
                {
                    throw new Exception("No se encontró el autor con el nombre especificado");
                }

                var autorDto = _mapper.Map<AutorLibro, AutorDto>(autor);
                return autorDto;
            }
        }
    }
}