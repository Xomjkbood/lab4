using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Laba4.Models;

public class Medicine
{
    public int MedicineID { get; set; }

    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Производитель")]
    public int ManufacturerID { get; set; }

    [Display(Name = "Категория")]
    public int CategoryID { get; set; }

    [Display(Name = "Дозировка")]
    public string? Dosage { get; set; }

    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [Display(Name = "Срок годности")]
    [DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; }

    [Display(Name = "Нужен рецепт")]
    public bool RequiresPrescription { get; set; }

    public Manufacturer? Manufacturer { get; set; }
    public Category? Category { get; set; }
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
