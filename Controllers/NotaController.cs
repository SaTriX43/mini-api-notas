using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta;
using Mini_API_de_Notas.Dtos.NotaDtosCarpeta;
using Mini_API_de_Notas.Services.NotaServiceCarpeta;

namespace Mini_API_de_Notas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotaController : ControllerBase
    {
        private readonly INotaService _notaService;

        public NotaController(INotaService notaService)
        {
            _notaService = notaService;
        }

        [HttpGet("obtener-notas")]
        public async Task<IActionResult> ObtenerNotas()
        {
            var notas = await _notaService.ObtenerNotas();
            return Ok(new
            {
                success = true,
                valor = notas.Value
            });
        }

        [HttpGet("obtener-nota/{id}")]
        public async Task<IActionResult> ObtenerNotaPorId(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            var notaEncontrada = await _notaService.ObtenerNotaPorId(id);

            if (notaEncontrada.IsFailure)
            {
                return NotFound(new
                {
                    success = false,
                    error = notaEncontrada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = notaEncontrada.Value
            });
        }

        [HttpPost("crear-nota/{categoriaId}")]
        public async Task<IActionResult> CrearNota([FromBody] NotaCrearDto notaCrear, int categoriaId)
        {
            if(categoriaId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = $"Su id no puede ser menor o igual a 0"
                });
            }

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var notaCreada = await _notaService.CrearNota(notaCrear, categoriaId);

            if (notaCreada.IsFailure) {
                return BadRequest(new
                {
                    success = false,
                    error = notaCreada.Error
                });
            }

            return CreatedAtAction(
                nameof(ObtenerNotaPorId),
                new {id = notaCreada.Value.Id},
                notaCreada.Value
            );
        }

        [HttpPut("actualizar-nota/{id}")]
        public async Task<IActionResult> ActualizarNota([FromBody] NotaCrearDto notaActualizar, int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var notaActualizada = await _notaService.ActualizarNota(notaActualizar, id);

            if (notaActualizada.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = notaActualizada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = notaActualizada.Value
            });
        }

        [HttpDelete("eliminar-nota/{id}")]
        public async Task<IActionResult> EliminarNota(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            var notaEliminada = await _notaService.EliminarNota(id);

            if (notaEliminada.IsFailure)
            {
                return NotFound(new
                {
                    success = false,
                    error = notaEliminada.Error
                });
            }

            return NoContent();
        }
    }
}
