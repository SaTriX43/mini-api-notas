using Microsoft.Extensions.Diagnostics.HealthChecks;
using Mini_API_de_Notas.Dtos.NotaDtosCarpeta;

namespace Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta
{
    public class CategoriaNotasDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<NotaDto> Notas { get; set; }
    }
}
