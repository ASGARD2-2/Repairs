using Microsoft.EntityFrameworkCore;
using Repairs.Models;

namespace Repairs.Services;

public record WarrantyRow(int Id, string DeviceName, DateOnly CompletedOn, DateOnly EndsOn, int DaysLeft);

public static class WarrantyCalculator
{
    public static DateOnly? EndsOn(Repair r) =>
        r.CompletedOn is DateOnly done ? done.AddDays(r.WarrantyDays) : null;

    public static bool IsActive(Repair r, DateOnly today) =>
        r.WarrantyDays > 0 && EndsOn(r) is DateOnly end && end >= today;

    public static async Task<List<WarrantyRow>> ActiveAsync(IQueryable<Repair> query, DateOnly today)
    {
        var rows = await query
            .Where(r => r.CompletedOn != null && r.WarrantyDays > 0
                        && r.CompletedOn.Value.AddDays(r.WarrantyDays) >= today)
            .Select(r => new { r.Id, r.DeviceName, Done = r.CompletedOn!.Value, r.WarrantyDays })
            .ToListAsync();

        return rows
            .Select(r =>
            {
                var end = r.Done.AddDays(r.WarrantyDays);
                return new WarrantyRow(r.Id, r.DeviceName, r.Done, end, end.DayNumber - today.DayNumber);
            })
            .OrderBy(w => w.EndsOn)
            .ToList();
    }
}
