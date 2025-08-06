using Microsoft.EntityFrameworkCore;
using CatalogoPeliculas.Models;

namespace CatalogoPeliculas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Pelicula> Peliculas { get; set; }
    }
}
