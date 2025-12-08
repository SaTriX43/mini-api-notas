using Mini_API_de_Notas.Dtos.NotaDtosCarpeta;
using Mini_API_de_Notas.Models;

namespace Mini_API_de_Notas.Services.NotaServiceCarpeta
{
    public interface INotaService
    {
        public Task<Result<List<NotaDto>>> ObtenerNotas();
        public Task<Result<NotaDto>> CrearNota(NotaCrearDto notaCrear, int categoriaId);
        public Task<Result<NotaDto>> ObtenerNotaPorId(int id);
        public Task<Result<NotaDto>> ActualizarNota(NotaCrearDto notaActualizar, int id);
        public Task<Result> EliminarNota(int id);
    }
}
