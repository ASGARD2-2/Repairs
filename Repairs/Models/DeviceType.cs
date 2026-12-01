using System.ComponentModel.DataAnnotations;

namespace Repairs.Models;

public class DeviceType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте тип пристрою, наприклад «Ноутбук»")]
    [StringLength(50, ErrorMessage = "Назва типу має бути не довша за 50 символів")]
    public string Name { get; set; } = "";
}
