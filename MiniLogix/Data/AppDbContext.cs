using Microsoft.EntityFrameworkCore;
using MiniLogix.Models;

namespace MiniLogix.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<Referencia> Referencia { get; set; }
    }
}


