using System.ComponentModel.DataAnnotations;

namespace Repairs.Models;

public class Repair
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте пристрій, наприклад «Ноутбук HP 250 G8»")]
    [StringLength(100, ErrorMessage = "Назва пристрою має бути не довша за 100 символів")]
    public string DeviceName { get; set; } = "";   // обов'язкова

    [StringLength(500, ErrorMessage = "Опис несправності має бути не довший за 500 символів")]
    public string? Problem { get; set; }           // може бути порожнім

    public DateOnly ReceivedOn { get; set; }
    public DateOnly? CompletedOn { get; set; }     // поки ремонт іде - порожня

    [Range(0, 100000, ErrorMessage = "Вартість ремонту має бути від 0 до 100 000 грн")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Вартість запчастин має бути від 0 до 100 000 грн")]
    public decimal PartsCost { get; set; }

    [Range(0, 365, ErrorMessage = "Гарантія може бути від 0 до 365 днів")]
    public int WarrantyDays { get; set; }          // днів

    public RepairStatus Status { get; set; }

    // тільки для пошуку
    public string DeviceNameSearch { get; set; } = "";

    public int DeviceTypeId { get; set; }          // зовнішній ключ
    public DeviceType? DeviceType { get; set; }    // навігаційна властивість

    public int ServiceTypeId { get; set; }
    public ServiceType? ServiceType { get; set; }
}
