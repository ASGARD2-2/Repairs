using Microsoft.EntityFrameworkCore;
using Repairs.Models;

namespace Repairs.Data;

public class RepairsContext : DbContext
{
    public RepairsContext(DbContextOptions<RepairsContext> options)
        : base(options) { }

    public DbSet<Repair> Repairs => Set<Repair>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // в SQLite немає decimal, тому гроші зберігаю як double
        b.Entity<Repair>().Property(x => x.Price).HasConversion<double>();
        b.Entity<Repair>().Property(x => x.PartsCost).HasConversion<double>();

        b.Entity<Repair>()
            .HasIndex(x => new { x.DeviceName, x.ReceivedOn })
            .IsUnique();
    }
}
