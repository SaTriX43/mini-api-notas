using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Notas.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}
