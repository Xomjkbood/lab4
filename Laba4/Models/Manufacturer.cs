using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Laba4.Models;

public class Manufacturer
{
    public int ManufacturerID { get; set; }

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Страна")]
    public string Country { get; set; } = string.Empty;

    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
}
