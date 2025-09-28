using EfCoreDbsPerformance.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreDbsPerformance.Data
{
    public class SqliteDbContext : DbContext
    {
        public DbSet<Person> People { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Department> Departments { get; set; }

        public SqliteDbContext(DbContextOptions<SqliteDbContext> options)
        : base(options)
        {
        }
    }
}
