using Microsoft.EntityFrameworkCore;
using Mini_API_de_Notas.Models;

namespace Mini_API_notas.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Nota> Notas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>()
                .HasMany(c => c.Notas)
                .WithOne(n => n.Categoria)
                .HasForeignKey(n => n.CategoriaId)
                .OnDelete(DeleteBehavior.Cascade); // opcional, pero recomendado
        }
    }
}
