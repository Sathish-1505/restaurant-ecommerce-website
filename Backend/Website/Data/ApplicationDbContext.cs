using Microsoft.EntityFrameworkCore;
using Website.Models;

namespace Website.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {

        }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Signing> signings { get; set; }
        public DbSet<Loging> logings { get; set; }
    }
}
