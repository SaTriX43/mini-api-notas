using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Notas.Models
{
    public class Nota
    {
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; }
        public string? Contenido { get; set; } = null;
        public DateTime FechaCreacion { get; set; }
        public int CategoriaId {  get; set; }
        public Categoria Categoria { get; set; }
    }
}
