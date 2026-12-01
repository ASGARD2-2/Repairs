using Microsoft.EntityFrameworkCore;
using Repairs.Models;

namespace Repairs.Data;

public class RepairsContext : DbContext
{
    public RepairsContext(DbContextOptions<RepairsContext> options)
        : base(options) { }

    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // в SQLite немає decimal, тому гроші зберігаю як double
        b.Entity<Repair>().Property(x => x.Price).HasConversion<double>();
        b.Entity<Repair>().Property(x => x.PartsCost).HasConversion<double>();

        b.Entity<Repair>()
            .HasIndex(x => new { x.DeviceName, x.ReceivedOn })
            .IsUnique();

        b.Entity<Repair>()
            .HasOne(x => x.DeviceType)
            .WithMany()
            .HasForeignKey(x => x.DeviceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Repair>()
            .HasOne(x => x.ServiceType)
            .WithMany()
            .HasForeignKey(x => x.ServiceTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
