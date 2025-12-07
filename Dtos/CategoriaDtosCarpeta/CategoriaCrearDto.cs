using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Notas.Dtos.CategoriaDtosCarpeta
{
    public class CategoriaCrearDto
    {
        [Required(ErrorMessage = "EL nombre es requerido")]
        [MaxLength(100, ErrorMessage ="El nombre de la categoria no puede tener mas de 100 caracteres")]
        public string Nombre { get; set; }
    }
}
