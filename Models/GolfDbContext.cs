using Microsoft.EntityFrameworkCore;

namespace GolfCast_JacksonWilliams_MIST450sec1.Models
{
    public class GolfDbContext : DbContext
    {
        public GolfDbContext(DbContextOptions<GolfDbContext> options)
            : base(options)
        {
        }

        public DbSet<GolfCourse> GolfCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GolfCourse>()
                .Property(g => g.GreenFee)
                .HasPrecision(10, 2);
        }
    }
}