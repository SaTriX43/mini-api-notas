using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Notas.Dtos.NotaDtosCarpeta
{
    public class NotaCrearDto
    {
        [Required(ErrorMessage = "El titulo de la nota es requerido")]
        [MaxLength(100, ErrorMessage ="La nota no puede tener mas de 100 caracteres")]
        public string Titulo { get; set; }
        public string? Contenido { get; set; }
    }
}
