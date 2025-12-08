using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.DALs.NotaRepositoryCarpeta
{
    public interface INotaRepository
    {
        public Task<List<Nota>> ObtenerNotas();
        public Task<Nota?> ObtenerNotaPorTitulo(string titulo);
        public Task<Nota?> ObtenerNotaPorId(int id);
        public Task<Nota> CrearNota(Nota nota);
        public Task<Nota> ActualizarNota(Nota nota, int id);
        public Task EliminarNota( int id);
    }
}
