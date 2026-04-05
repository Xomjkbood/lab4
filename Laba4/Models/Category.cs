using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Laba4.Models;

public class Category
{
    public int CategoryID { get; set; }

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
}
