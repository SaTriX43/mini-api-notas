using Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta;
using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.Services.CategoriaServiceCarpeta
{
    public interface ICategoriaService
    {
        public Task<Result<CategoriaDto>> ObtenerCategoriaPorId(int id);
        public Task<Result<CategoriaDto>> CrearCategoria(CategoriaCrearDto categoria);
        public Task<Result<List<CategoriaDto>>> ObtenerCategorias();
        public Task<Result<CategoriaDto>> ActualizarCategoria(CategoriaCrearDto categoriaActualizar, int id);
        public Task<Result> EliminarCategoria(int id);
        public Task<Result<CategoriaNotasDto>> ObtenerCategoriaNotasId(int id);
    }
}
