using Microsoft.EntityFrameworkCore;
using Mini_API_de_Notas.Models;
using Mini_API_notas.Models;

namespace Mini_API_de_Notas.DALs.NotaRepositoryCarpeta
{
    public class NotaRepository : INotaRepository
    {
        private readonly ApplicationDbContext _context;

        public NotaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Nota>> ObtenerNotas()
        {
            var notas = await _context.Notas.ToListAsync();
            return notas;
        }
        public async Task<Nota?> ObtenerNotaPorTitulo(string titulo)
        {
            var nota = await _context.Notas.FirstOrDefaultAsync(n => n.Titulo == titulo);
            return nota;
        }
        public async Task<Nota?> ObtenerNotaPorId(int id)
        {
            var notaEncontrada = await _context.Notas.FirstOrDefaultAsync(n => n.Id == id);
            return notaEncontrada;
        }
        public async Task<Nota> CrearNota(Nota nota)
        {
            _context.Notas.Add(nota);
            await _context.SaveChangesAsync();
            return nota;
        }
        public async Task<Nota> ActualizarNota(Nota nota, int id)
        {
            var notaEncontrada = await _context.Notas.FirstOrDefaultAsync(n => n.Id == id);

            notaEncontrada.Titulo = nota.Titulo;
            if(nota.Contenido != null)
            {
                notaEncontrada.Contenido = nota.Contenido;
            }

            await _context.SaveChangesAsync();

            return notaEncontrada;

        }
        public async Task EliminarNota(int id)
        {
            var notaEncontrada = await _context.Notas.FirstOrDefaultAsync(n => n.Id == id);
            _context.Notas.Remove(notaEncontrada);
            await _context.SaveChangesAsync();
        }
    }
}
