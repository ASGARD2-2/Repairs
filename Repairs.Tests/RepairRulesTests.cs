using Repairs.Models;

namespace Repairs.Tests;

public class RepairRulesTests
{
    private static Repair Valid() => new()
    {
        DeviceName = "Ноутбук HP 250 G8",
        ReceivedOn = new DateOnly(2026, 9, 12),
        CompletedOn = new DateOnly(2026, 9, 13),
        Price = 1450m,
        PartsCost = 1100m,
        Status = RepairStatus.Issued
    };

    [Fact]
    public void CorrectRepairHasNoError()
    {
        Assert.Null(RepairRules.Validate(Valid()));
    }

    [Fact]
    public void CompletedBeforeReceivedIsError()
    {
        var r = Valid();
        r.CompletedOn = new DateOnly(2026, 9, 10);

        Assert.Equal("Дата завершення не може бути раніше за дату прийому", RepairRules.Validate(r));
    }

    [Fact]
    public void CompletedOnSameDayIsAllowed()
    {
        var r = Valid();
        r.CompletedOn = r.ReceivedOn;

        Assert.Null(RepairRules.Validate(r));
    }

    [Fact]
    public void PartsMoreExpensiveThanRepairIsError()
    {
        var r = Valid();
        r.PartsCost = 2000m;

        Assert.Equal("Запчастини не можуть коштувати більше, ніж увесь ремонт", RepairRules.Validate(r));
    }

    [Theory]
    [InlineData(RepairStatus.Done)]
    [InlineData(RepairStatus.Issued)]
    public void FinishedRepairWithoutCompletedDateIsError(RepairStatus status)
    {
        var r = Valid();
        r.CompletedOn = null;
        r.Status = status;

        Assert.NotNull(RepairRules.Validate(r));
    }

    [Theory]
    [InlineData(RepairStatus.Accepted)]
    [InlineData(RepairStatus.InProgress)]
    public void RepairInProgressMayHaveNoCompletedDate(RepairStatus status)
    {
        var r = Valid();
        r.CompletedOn = null;
        r.Status = status;

        Assert.Null(RepairRules.Validate(r));
    }
}
