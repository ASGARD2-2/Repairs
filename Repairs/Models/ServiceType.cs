using System.ComponentModel.DataAnnotations;

namespace Repairs.Models;

public class ServiceType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте вид послуги, наприклад «Чистка і профілактика»")]
    [StringLength(80, ErrorMessage = "Назва послуги має бути не довша за 80 символів")]
    public string Name { get; set; } = "";
}
