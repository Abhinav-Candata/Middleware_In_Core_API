using Microsoft.EntityFrameworkCore;
using linq.Domain.Entities;

namespace linq.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Student> students { get; set; }
        public DbSet<Subject> subjects { get; set; }
        public DbSet<Mark> marks { get; set; }
    }
}
