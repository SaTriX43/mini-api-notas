namespace Mini_API_de_Notas.Dtos.NotaDtosCarpeta
{
    public class NotaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string? Contenido { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CategoriaId { get; set; }
    }
}
