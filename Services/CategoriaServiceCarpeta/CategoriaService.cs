using Mini_API_de_Notas.DALs.CategoriaRepositoryCarpeta;
using Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta;
using Mini_API_de_Notas.Dtos.NotaDtosCarpeta;
using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.Services.CategoriaServiceCarpeta
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<Result<List<CategoriaDto>>> ObtenerCategorias()
        {
            var categorias = await _categoriaRepository.ObtenerCategorias();

            var categoriasDto = categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
            }).ToList();

            return Result<List<CategoriaDto>>.Success(categoriasDto);
        }

        public async Task<Result<CategoriaDto>> ObtenerCategoriaPorId(int id)
        {
            var categoriaEncontrada = await _categoriaRepository.ObtenerCategoriaPorId(id);

            if (categoriaEncontrada == null) {
                return Result<CategoriaDto>.Failure($"Categoria con id = {id} no existe");
            }

            var categoriaEncontradaDto = new CategoriaDto
            {
                Id = categoriaEncontrada.Id,
                Nombre = categoriaEncontrada.Nombre
            };

            return Result<CategoriaDto>.Success(categoriaEncontradaDto);
        }
        public async Task<Result<CategoriaDto>> CrearCategoria(CategoriaCrearDto categoriaCrear)
        {
            var categoriaEncontrada = await _categoriaRepository.ObtenerCategoriaPorNombre(categoriaCrear.Nombre);

            var nombreCategoriaNormalizado = categoriaCrear.Nombre.Trim().ToLower();

            if(categoriaEncontrada != null)
            {
                return Result<CategoriaDto>.Failure($"Ya existe una categoria con nombre = {nombreCategoriaNormalizado}");
            }


            var categoriaModel = new Categoria
            {
                Nombre = nombreCategoriaNormalizado,
            };

            var categoriaCreada = await _categoriaRepository.CrearCategoria(categoriaModel);

            if(categoriaCreada == null)
            {
                return Result<CategoriaDto>.Failure("No se pudo crear su categoria");
            }

            var categoriaCreadaDto = new CategoriaDto
            {
                Id = categoriaCreada.Id,
                Nombre = categoriaCreada.Nombre
            };

            return Result<CategoriaDto>.Success(categoriaCreadaDto);
        }
        public async Task<Result<CategoriaDto>> ActualizarCategoria(CategoriaCrearDto categoriaActualizar, int id)
        {
            var categoriaExiste = await _categoriaRepository.ObtenerCategoriaPorId(id);

            if(categoriaExiste == null)
            {
                return Result<CategoriaDto>.Failure($"Su categoria con id = {id} no existe");
            }
            
            var nombreNormalizado = categoriaActualizar.Nombre.Trim().ToLower();
            var categoriaExistenteNombre = await _categoriaRepository.ObtenerCategoriaPorNombre(nombreNormalizado);

            if(categoriaExistenteNombre != null)
            {
                return Result<CategoriaDto>.Failure($"Categoria con nombre = {nombreNormalizado} ya existe");
            }

            var categoriaModel = new Categoria
            {
                Nombre = nombreNormalizado,
            };

            var categoriaActualizada = await _categoriaRepository.ActualizarCategoria(categoriaModel, id);

            var categoriaActualizadaDto = new CategoriaDto
            {
                Id = categoriaActualizada.Id,
                Nombre = categoriaActualizada.Nombre
            };

            return Result<CategoriaDto>.Success(categoriaActualizadaDto);
        }
        public async Task<Result> EliminarCategoria(int id)
        {
            var categoriaEncontrada = await _categoriaRepository.ObtenerCategoriaPorId(id);

            if( categoriaEncontrada == null)
            {
                return Result.Failure($"Su categoria con id = {id} no existe");
            }

            await _categoriaRepository.EliminarCategoria(id);

            return Result.Success();
        }
        public async Task<Result<CategoriaNotasDto>> ObtenerCategoriaNotasId(int id)
        {
            var categoriaExistente = await _categoriaRepository.ObtenerCategoriaPorId(id);

            if(categoriaExistente == null)
            {
                return Result<CategoriaNotasDto>.Failure($"Su categoria con id = {id} no existe");
            }

            var categoriaNotasModel = await _categoriaRepository.ObtenerCategoriaNotasId(id);

            var categoriaNotasDto = new CategoriaNotasDto
            {
                Id = categoriaNotasModel.Id,
                Nombre = categoriaNotasModel.Nombre,
                Notas = categoriaNotasModel.Notas.Select(n => new NotaDto
                {
                    Id = n.Id,
                    Contenido = n.Contenido,
                    FechaCreacion = n.FechaCreacion,
                    CategoriaId = n.CategoriaId,
                    Titulo = n.Titulo,
                }).ToList()
            };

            return Result<CategoriaNotasDto>.Success(categoriaNotasDto);
        }
    }
}
