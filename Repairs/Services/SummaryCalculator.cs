using Microsoft.EntityFrameworkCore;
using Repairs.Models;

namespace Repairs.Services;

public record SummaryRow(string Name, int Count, decimal Total);

public static class SummaryCalculator
{
    // показник 1: за типом пристрою
    public static async Task<List<SummaryRow>> ByDeviceTypeAsync(IQueryable<Repair> query) =>
        await query
            .GroupBy(x => x.DeviceType!.Name)
            .OrderByDescending(g => g.Sum(x => x.Price))
            .Select(g => new SummaryRow(g.Key, g.Count(), g.Sum(x => x.Price)))
            .ToListAsync();

    // показник 2: за місяцем прийому
    public static async Task<List<SummaryRow>> ByMonthAsync(IQueryable<Repair> query)
    {
        var raw = await query
            .GroupBy(x => new { x.ReceivedOn.Year, x.ReceivedOn.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(x => x.Price)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new SummaryRow($"{r.Month:D2}.{r.Year}", r.Count, r.Total))
            .ToList();
    }

    // показник 3: загальний
    public static async Task<SummaryRow> TotalAsync(IQueryable<Repair> query) =>
        new SummaryRow(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(x => x.Price));
}
