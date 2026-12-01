using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repairs.Data;
using Repairs.Models;

namespace Repairs.Tests;

public abstract class DbTestBase : IDisposable
{
    private readonly SqliteConnection connection;
    protected readonly RepairsContext db;

    protected DbTestBase()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<RepairsContext>()
            .UseSqlite(connection)
            .Options;

        db = new RepairsContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    protected DeviceType Device(string name)
    {
        var d = new DeviceType { Name = name };
        db.DeviceTypes.Add(d);
        return d;
    }

    protected ServiceType Service(string name)
    {
        var s = new ServiceType { Name = name };
        db.ServiceTypes.Add(s);
        return s;
    }

    protected Repair NewRepair(string deviceName, DeviceType device, ServiceType service,
        DateOnly receivedOn, decimal price, DateOnly? completedOn = null, int warrantyDays = 0)
    {
        var r = new Repair
        {
            DeviceName = deviceName,
            DeviceNameSearch = deviceName.ToLowerInvariant(),
            DeviceType = device,
            ServiceType = service,
            ReceivedOn = receivedOn,
            CompletedOn = completedOn,
            Price = price,
            WarrantyDays = warrantyDays,
            Status = completedOn is null ? RepairStatus.InProgress : RepairStatus.Issued
        };
        db.Repairs.Add(r);
        return r;
    }
}
