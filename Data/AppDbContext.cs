using Microsoft.EntityFrameworkCore;
using MiniTestDocker.Models;

namespace MiniTestDocker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Food> Foods { get; set; }
    }
}