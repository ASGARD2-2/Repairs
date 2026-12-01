namespace Repairs.Models;

public static class RepairStatusExtensions
{
    public static string ToUkrainian(this RepairStatus status) => status switch
    {
        RepairStatus.Accepted => "Прийнято",
        RepairStatus.InProgress => "У роботі",
        RepairStatus.Done => "Готово",
        RepairStatus.Issued => "Видано",
        _ => status.ToString()
    };
}
