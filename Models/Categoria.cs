namespace Mini_API_de_Notas.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public ICollection<Nota> Notas { get; set; }
    }
}
