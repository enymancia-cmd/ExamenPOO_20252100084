using Microsoft.EntityFrameworkCore;
using ExamenPOO_20252100084.Models;
namespace ExamenPOO_20252100084.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
    }
}