using Microsoft.EntityFrameworkCore;
using MiPruebaTecnica.Models;

namespace MiPruebaTecnica.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}