using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.DALs.CategoriaRepositoryCarpeta
{
    public interface ICategoriaRepository
    {
        public Task<List<Categoria>> ObtenerCategorias();
        public Task<Categoria?> ObtenerCategoriaPorNombre(string nombreCategoria);
        public Task<Categoria?> ObtenerCategoriaPorId(int id);
        public Task<Categoria> CrearCategoria(Categoria categoria);
        public Task<Categoria> ActualizarCategoria(Categoria categoria, int id);
        public Task EliminarCategoria(int id);
        public Task<Categoria> ObtenerCategoriaNotasId(int id);
    }
}
