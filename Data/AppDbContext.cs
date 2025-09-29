using Microsoft.EntityFrameworkCore;
using GestionVol.Models;

namespace GestionVol.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pilote> Pilotes { get; set; }
        public DbSet<Avion> Avions { get; set; }
        public DbSet<Vol> Vols { get; set; }
    }
}
