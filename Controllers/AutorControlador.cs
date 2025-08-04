using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tienda.Microservicios.Autor.Api.Aplication; // Asegúrate que los espacios de nombres sean correctos
using Microsoft.AspNetCore.Authorization;

namespace Tienda.Microservicios.Autor.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AutorControlador : ControllerBase
    {
        private readonly IMediator _mediator;

        public AutorControlador(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        // POST: api/Autor
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Unit>> Crear([FromBody] Nuevo.Ejecuta data)
        {
            return await _mediator.Send(data);
        }


        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<AutorDto>>> GetAutores()
        {
            return await _mediator.Send(new Consulta.ListaAutor());
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<AutorDto>> GetAutorLibro(string id)
        {
            return await _mediator.Send(new ConsultarFiltro.AutorUnico { AutorGuid = id });
        }

        [Authorize]
        [HttpGet("nombre/{nombre}")]
        public async Task<ActionResult<AutorDto>> GetAutorPorNombre(string nombre)
        {
            return await _mediator.Send(new ConsultarNombre.AutorUnico { NombreAutor = nombre });
        }

    }
}