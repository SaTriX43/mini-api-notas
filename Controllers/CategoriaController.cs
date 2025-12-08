using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta;
using Mini_API_de_Notas.Services.CategoriaServiceCarpeta;

namespace Mini_API_de_Notas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet("obtener-categorias")]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var categorias = await _categoriaService.ObtenerCategorias();
            return Ok(new
            {
                success = true,
                valor = categorias.Value
            });
        }

        [HttpGet("obtener-categoria/{id}")]
        public async Task<IActionResult> ObtenerCategoriaPorId(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            var categoriaEncontrada = await _categoriaService.ObtenerCategoriaPorId(id);

            if(categoriaEncontrada.IsFailure)
            {
                return NotFound(new
                {
                    success = false,
                    error = categoriaEncontrada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = categoriaEncontrada.Value
            });
        }
        [HttpGet("obtener-categoria-notas/{categoriaId}")]
        public async Task<IActionResult> ObtenerCategoriaNotasId(int categoriaId)
        {
            if (categoriaId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = $"Su id no puede ser menor o igual a 0"
                });
            }
            var categoriaNotas = await _categoriaService.ObtenerCategoriaNotasId(categoriaId);

            if (categoriaNotas.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = categoriaNotas.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = categoriaNotas.Value
            });
        }

        [HttpPost("crear-categoria")]
        public async Task<IActionResult> CrearCategoria([FromBody] CategoriaCrearDto categoriaCrear)
        {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var categoriaCreada = await _categoriaService.CrearCategoria(categoriaCrear);

            if(categoriaCreada.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = categoriaCreada.Error
                });
            }

            return CreatedAtAction(
                nameof(ObtenerCategoriaPorId),
                new {id = categoriaCreada.Value.Id},
                categoriaCreada.Value
            );
        }

        [HttpPut("actualizar-categoria/{id}")]
        public async Task<IActionResult> ActualizarCategoria([FromBody] CategoriaCrearDto categoriaActualizar, int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categoriaActualizada = await _categoriaService.ActualizarCategoria(categoriaActualizar,id);

            if (categoriaActualizada.IsFailure) {
                return BadRequest(new
                {
                    success = false,
                    error = categoriaActualizada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = categoriaActualizada.Value
            });
        }

        [HttpDelete("eliminar-categoria/{id}")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "El id no puede ser menor o igual a 0"
                });
            }

            var tareaEliminada = await _categoriaService.EliminarCategoria(id);

            if (tareaEliminada.IsFailure) {
                return NotFound(new
                {
                    success = false,
                    error = tareaEliminada.Error
                });
            }

            return NoContent();
        }
    }
}
