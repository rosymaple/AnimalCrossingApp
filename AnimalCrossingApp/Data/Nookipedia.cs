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

        public DbSet<Villager> Villagers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Villager>()
                .HasIndex(v => v.NookId)
                .IsUnique();
        }
    }
}
