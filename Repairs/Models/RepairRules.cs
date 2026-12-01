namespace Repairs.Models;

public static class RepairRules
{
    public static string? Validate(Repair r)
    {
        if (r.CompletedOn is DateOnly done && done < r.ReceivedOn)
            return "Дата завершення не може бути раніше за дату прийому";

        if (r.PartsCost > r.Price)
            return "Запчастини не можуть коштувати більше, ніж увесь ремонт";

        if (r.Status is RepairStatus.Done or RepairStatus.Issued && r.CompletedOn is null)
            return "Для стану «Готово» або «Видано» зазначте дату завершення";

        return null;
    }
}
