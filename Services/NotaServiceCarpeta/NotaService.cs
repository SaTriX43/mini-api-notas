using Mini_API_de_Notas.DALs.CategoriaRepositoryCarpeta;
using Mini_API_de_Notas.DALs.NotaRepositoryCarpeta;
using Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta;
using Mini_API_de_Notas.Dtos.NotaDtosCarpeta;
using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.Services.NotaServiceCarpeta
{
    public class NotaService : INotaService
    {
        private readonly INotaRepository _notaRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public NotaService(INotaRepository notaRepository, ICategoriaRepository categoriaRepository)
        {
            _notaRepository = notaRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<Result<List<NotaDto>>> ObtenerNotas()
        {
            var notas = await _notaRepository.ObtenerNotas();

            var notasDto = notas.Select(n => new NotaDto
            {
                Id = n.Id,
                Titulo = n.Titulo,
                Contenido = n.Contenido,
                CategoriaId = n.CategoriaId,
                FechaCreacion = n.FechaCreacion
            }).ToList();

            return Result<List<NotaDto>>.Success(notasDto);
        }
        public async Task<Result<NotaDto>> ObtenerNotaPorId(int id)
        {
            var notaEncontrada = await _notaRepository.ObtenerNotaPorId(id);

            if (notaEncontrada == null)
            {
                return Result<NotaDto>.Failure($"Nota con id = {id} no existe");
            }

            var notaEncontradaDto = new NotaDto
            {
                Id = notaEncontrada.Id,
                Titulo = notaEncontrada.Titulo,
                Contenido = notaEncontrada.Contenido,
                FechaCreacion = notaEncontrada.FechaCreacion,
                CategoriaId = notaEncontrada.CategoriaId
            };

            return Result<NotaDto>.Success(notaEncontradaDto);
        }
        public async Task<Result<NotaDto>> CrearNota(NotaCrearDto notaCrear, int categoriaId)
        {
            var categoriaExistente = await _categoriaRepository.ObtenerCategoriaPorId(categoriaId);

            if(categoriaExistente == null)
            {
                return Result<NotaDto>.Failure($"Su categoria con id = {categoriaId} no existe");
            }

            var notaTituloNormalisada = notaCrear.Titulo.Trim().ToLower();

            var notaExistente = await _notaRepository.ObtenerNotaPorTitulo(notaTituloNormalisada);

            if(notaExistente != null)
            {
                return Result<NotaDto>.Failure($"La nota con titulo = {notaTituloNormalisada} ya existe");
            }

            var notaModel = new Nota
            {
                Titulo = notaTituloNormalisada,
                Contenido = notaCrear.Contenido,
                CategoriaId = categoriaId,
                FechaCreacion = DateTime.UtcNow
            };

            var notaCreada = await _notaRepository.CrearNota(notaModel);

            if(notaCreada == null)
            {
                return Result<NotaDto>.Failure("No se pudo crear su nota");
            }

            var notaCreadaDto = new NotaDto
            {
                Id = notaCreada.Id,
                Titulo = notaCreada.Titulo,
                CategoriaId = notaCreada.CategoriaId,
                Contenido = notaCreada.Contenido,
                FechaCreacion = notaCreada.FechaCreacion
            };

            return Result<NotaDto>.Success(notaCreadaDto);
        }
        public async Task<Result<NotaDto>> ActualizarNota(NotaCrearDto notaActualizar, int id)
        {
            var notaExiste = await _notaRepository.ObtenerNotaPorId(id);

            if (notaExiste == null)
            {
                return Result<NotaDto>.Failure($"Su nota con id = {id} no existe");
            }

            var tituloNormalizado = notaActualizar.Titulo.Trim().ToLower();
            var notaExistenteTitulo = await _notaRepository.ObtenerNotaPorTitulo(tituloNormalizado);

            if (notaExistenteTitulo != null)
            {
                return Result<NotaDto>.Failure($"Nota con titulo = {tituloNormalizado} ya existe");
            }

            var notaModel = new Nota
            {
                Titulo = tituloNormalizado,
                Contenido = notaActualizar.Contenido
            };

            var notaActualizada = await _notaRepository.ActualizarNota(notaModel, id);

            var notaActualizadaDto = new NotaDto
            {
                Id = notaActualizada.Id,
                Titulo = notaActualizada.Titulo,
                Contenido = notaActualizada.Contenido,
                CategoriaId = notaActualizada.CategoriaId,
                FechaCreacion = notaActualizada.FechaCreacion
            };

            return Result<NotaDto>.Success(notaActualizadaDto);
        }
        public async Task<Result> EliminarNota(int id)
        {
            var notaEncontrada = await _notaRepository.ObtenerNotaPorId(id);

            if (notaEncontrada == null)
            {
                return Result.Failure($"Su nota con id = {id} no existe");
            }

            await _notaRepository.EliminarNota(id);

            return Result.Success();
        }
    }
}
