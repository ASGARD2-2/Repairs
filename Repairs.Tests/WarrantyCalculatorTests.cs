using Repairs.Models;
using Repairs.Services;

namespace Repairs.Tests;

public class WarrantyCalculatorTests : DbTestBase
{
    private static readonly DateOnly Today = new(2026, 12, 2);

    [Fact]
    public void EndsOnIsCompletedDatePlusWarrantyDays()
    {
        var r = new Repair { CompletedOn = new DateOnly(2026, 9, 13), WarrantyDays = 90 };

        Assert.Equal(new DateOnly(2026, 12, 12), WarrantyCalculator.EndsOn(r));
    }

    [Fact]
    public void EndsOnIsNullWhileRepairIsNotCompleted()
    {
        var r = new Repair { CompletedOn = null, WarrantyDays = 30 };

        Assert.Null(WarrantyCalculator.EndsOn(r));
        Assert.False(WarrantyCalculator.IsActive(r, Today));
    }

    [Theory]
    [InlineData(10, 30, true)]
    [InlineData(30, 30, true)]    // останній день ще діє
    [InlineData(31, 30, false)]
    [InlineData(0, 0, false)]
    public void IsActiveChecksLastDayInclusive(int completedDaysAgo, int warrantyDays, bool expected)
    {
        var r = new Repair { CompletedOn = Today.AddDays(-completedDaysAgo), WarrantyDays = warrantyDays };

        Assert.Equal(expected, WarrantyCalculator.IsActive(r, Today));
    }

    [Fact]
    public async Task ActiveAsyncReturnsOnlyRepairsUnderWarrantySortedByEnd()
    {
        var laptop = Device("Ноутбук");
        var service = Service("Заміна накопичувача");
        NewRepair("Закінчилась", laptop, service, new DateOnly(2026, 9, 1), 500m, new DateOnly(2026, 9, 2), 30);
        NewRepair("Довга", laptop, service, new DateOnly(2026, 11, 10), 2300m, new DateOnly(2026, 11, 11), 90);
        NewRepair("Скоро кінець", laptop, service, new DateOnly(2026, 9, 12), 1450m, new DateOnly(2026, 9, 13), 90);
        NewRepair("Ще в роботі", laptop, service, new DateOnly(2026, 11, 24), 700m);
        NewRepair("Без гарантії", laptop, service, new DateOnly(2026, 11, 30), 300m, new DateOnly(2026, 12, 1), 0);
        await db.SaveChangesAsync();

        var result = await WarrantyCalculator.ActiveAsync(db.Repairs, Today);

        Assert.Equal(new[] { "Скоро кінець", "Довга" }, result.Select(w => w.DeviceName));
        Assert.Equal(10, result[0].DaysLeft);
        Assert.Equal(new DateOnly(2027, 2, 9), result[1].EndsOn);
    }

    [Fact]
    public async Task ActiveAsyncForEmptySetReturnsNoRows()
    {
        var result = await WarrantyCalculator.ActiveAsync(db.Repairs, Today);

        Assert.Empty(result);
    }
}
