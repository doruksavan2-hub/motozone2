using Microsoft.EntityFrameworkCore;
using quızman.Models;

namespace quızman.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Question> Questions { get; set; }
        public DbSet<Score> Scores { get; set; }
    }
}
