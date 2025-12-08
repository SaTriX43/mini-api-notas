using Microsoft.EntityFrameworkCore;
using Mini_API_de_Notas.Models;
using Mini_API_notas.Models;

namespace Mini_API_de_Notas.DALs.CategoriaRepositoryCarpeta
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoriaRepository(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<List<Categoria>> ObtenerCategorias()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return categorias;
        }
        public async Task<Categoria?> ObtenerCategoriaPorNombre(string nombre)
        {
            var categoriaEncontrada = await _context.Categorias.FirstOrDefaultAsync(c => c.Nombre == nombre);
            return categoriaEncontrada;
        }
        public async Task<Categoria?> ObtenerCategoriaPorId(int id)
        {
            var categoriaEncontrada = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            return categoriaEncontrada;
        }
        public async Task<Categoria> CrearCategoria(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }
        public async Task<Categoria> ActualizarCategoria(Categoria categoria, int id)
        {
            var categoriaEcontrada = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);

            categoriaEcontrada.Nombre = categoria.Nombre;
            await _context.SaveChangesAsync();

            return categoriaEcontrada;
        }
        public async Task EliminarCategoria(int id)
        {
            var categoriaEncontrada = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            _context.Categorias.Remove(categoriaEncontrada);
            await _context.SaveChangesAsync();
        }
        public async Task<Categoria> ObtenerCategoriaNotasId(int id)
        {
            var categoriaNotas = await _context.Categorias
                .Include(c => c.Notas)
                .FirstOrDefaultAsync(c => c.Id == id);

            return categoriaNotas;
        }
    }
}
