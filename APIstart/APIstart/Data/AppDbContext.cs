using APIstart.Models;
using Microsoft.EntityFrameworkCore;

namespace APIstart.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Room> Rooms { get; set; }
    }
}
