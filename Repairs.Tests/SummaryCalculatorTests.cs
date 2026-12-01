using Repairs.Services;

namespace Repairs.Tests;

public class SummaryCalculatorTests : DbTestBase
{
    [Fact]
    public async Task ByDeviceTypeForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.ByDeviceTypeAsync(db.Repairs);

        Assert.Empty(result);
    }

    [Fact]
    public async Task TotalForEmptySetIsZero()
    {
        var total = await SummaryCalculator.TotalAsync(db.Repairs);

        Assert.Equal(0, total.Count);
        Assert.Equal(0m, total.Total);
    }

    [Fact]
    public async Task RepairsOfOneDeviceTypeMergeIntoSingleRow()
    {
        var laptop = Device("Ноутбук");
        var cleaning = Service("Чистка");
        NewRepair("Ноутбук HP 250 G8", laptop, cleaning, new DateOnly(2026, 9, 12), 1450m);
        NewRepair("Ноутбук Acer Aspire 5", laptop, cleaning, new DateOnly(2026, 10, 14), 650m);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDeviceTypeAsync(db.Repairs);

        var row = Assert.Single(result);
        Assert.Equal("Ноутбук", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(2100m, row.Total, 2);
    }

    [Fact]
    public async Task SingleRepairGivesOneRowWithCountOne()
    {
        var printer = Device("Принтер");
        NewRepair("Принтер Canon G3411", printer, Service("Чистка"), new DateOnly(2026, 9, 18), 450m);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDeviceTypeAsync(db.Repairs);

        var row = Assert.Single(result);
        Assert.Equal(1, row.Count);
        Assert.Equal(450m, row.Total, 2);
    }

    [Fact]
    public async Task TotalEqualsSumOfPrices()
    {
        var laptop = Device("Ноутбук");
        var pc = Device("Системний блок");
        var service = Service("Діагностика");
        NewRepair("Ноутбук Dell 3520", laptop, service, new DateOnly(2026, 11, 3), 500m);
        NewRepair("ПК Ryzen 5 3600", pc, service, new DateOnly(2026, 11, 10), 2300m);
        NewRepair("ПК Core i3-10100", pc, service, new DateOnly(2026, 10, 7), 1300.50m);
        await db.SaveChangesAsync();

        var total = await SummaryCalculator.TotalAsync(db.Repairs);

        Assert.Equal(3, total.Count);
        Assert.Equal(4100.50m, total.Total, 2);
    }

    [Fact]
    public async Task ByDeviceTypeIsSortedByTotalDescending()
    {
        var laptop = Device("Ноутбук");
        var printer = Device("Принтер");
        var service = Service("Чистка");
        NewRepair("Принтер HP M15a", printer, service, new DateOnly(2026, 11, 16), 550m);
        NewRepair("Ноутбук ThinkPad T480", laptop, service, new DateOnly(2026, 11, 20), 2100m);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDeviceTypeAsync(db.Repairs);

        Assert.Equal(new[] { "Ноутбук", "Принтер" }, result.Select(r => r.Name));
    }

    [Fact]
    public async Task RepairsOfDifferentMonthsGoToDifferentRows()
    {
        var laptop = Device("Ноутбук");
        var service = Service("Чистка");
        NewRepair("Ноутбук 1", laptop, service, new DateOnly(2026, 9, 3), 100m);
        NewRepair("Ноутбук 2", laptop, service, new DateOnly(2026, 9, 25), 200m);
        NewRepair("Ноутбук 3", laptop, service, new DateOnly(2026, 11, 20), 300m);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.Repairs);

        Assert.Equal(2, result.Count);
        Assert.Equal("09.2026", result[0].Name);
        Assert.Equal(2, result[0].Count);
        Assert.Equal(300m, result[0].Total, 2);
        Assert.Equal("11.2026", result[1].Name);
        Assert.Equal(1, result[1].Count);
    }

    [Fact]
    public async Task SameMonthOfDifferentYearsIsNotMerged()
    {
        var laptop = Device("Ноутбук");
        var service = Service("Чистка");
        NewRepair("Ноутбук старий", laptop, service, new DateOnly(2025, 12, 5), 100m);
        NewRepair("Ноутбук новий", laptop, service, new DateOnly(2026, 12, 1), 200m);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.Repairs);

        Assert.Equal(new[] { "12.2025", "12.2026" }, result.Select(r => r.Name));
    }
}
