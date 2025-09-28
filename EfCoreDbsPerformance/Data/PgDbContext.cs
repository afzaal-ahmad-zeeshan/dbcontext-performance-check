using EfCoreDbsPerformance.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreDbsPerformance.Data
{
    public class PgDbContext : DbContext
    {
        public DbSet<Person> People { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Department> Departments { get; set; }

        public PgDbContext(DbContextOptions<PgDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("dbsperformance");
        }
    }
}
