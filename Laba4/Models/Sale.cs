using System;
using System.ComponentModel.DataAnnotations;

namespace Laba4.Models;

public class Sale
{
    public int SaleID { get; set; }

    [Display(Name = "Дата")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [Display(Name = "Чек №")]
    public string? Receipt { get; set; }

    [Display(Name = "Лекарство")]
    public int MedicineID { get; set; }

    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Display(Name = "Сумма")]
    public decimal Amount { get; set; }

    [Display(Name = "Фармацевт")]
    public string? Pharmacist { get; set; }

    public Medicine? Medicine { get; set; }
}
