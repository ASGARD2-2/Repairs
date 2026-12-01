namespace Repairs.Models;

public class Repair
{
    public int Id { get; set; }
    public string DeviceName { get; set; } = "";   // обов'язкова
    public string? Problem { get; set; }           // може бути порожнім
    public DateOnly ReceivedOn { get; set; }
    public DateOnly? CompletedOn { get; set; }     // поки ремонт іде - порожня
    public decimal Price { get; set; }
    public decimal PartsCost { get; set; }
    public int WarrantyDays { get; set; }          // днів
    public RepairStatus Status { get; set; }
}
