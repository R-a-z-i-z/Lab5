
using Microsoft.EntityFrameworkCore;
using Lab5.Models; // Add this line to import the Lab5.Models namespace

namespace Lab5.Data
{
    public class PredictionDataContext : DbContext
    {
        public PredictionDataContext(DbContextOptions<PredictionDataContext> options) : base(options)
        {
        }

        // DbSet for Prediction entity objects
        public DbSet<Prediction> Predictions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set table name 
            modelBuilder.Entity<Prediction>().ToTable("Prediction");
        }
    }
}
