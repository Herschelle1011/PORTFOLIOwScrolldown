using Microsoft.EntityFrameworkCore;
using MyPortfolio.Models;

namespace MyPortfolio
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
    }
}
