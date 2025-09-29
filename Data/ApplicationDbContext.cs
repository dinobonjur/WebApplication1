using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GatePass> GatePass { get; set; }
        public DbSet<LockerRequest> LockerRequest { get; set; }
        public DbSet<ActivityReservation> ActivityReservation { get; set; }
    }
}
