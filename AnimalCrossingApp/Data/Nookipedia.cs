using AnimalCrossingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCrossingApp.Data
{
    public class Nookipedia : DbContext
    {
        public Nookipedia(DbContextOptions<Nookipedia> options)
            : base(options)
        {
        }

        // villagers table in the local database
        public DbSet<Villager> Villagers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // only one instance of NookId can exist in the database
            modelBuilder.Entity<Villager>()
                .HasIndex(v => v.NookId)
                .IsUnique();
        }
    }
}
