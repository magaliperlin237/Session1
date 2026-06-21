using Microsoft.EntityFrameworkCore;

namespace ConsoleApp
{
    public class ConsoleDbContext : DbContext
    {
        public DbSet<Etudiant> Etudiants { get; set; }

        public ConsoleDbContext()
        {           
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
                => options.UseSqlite($"Data Source=console.db");
    }
}
