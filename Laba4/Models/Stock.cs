using System;
using System.ComponentModel.DataAnnotations;

namespace Laba4.Models;

public class Stock
{
    public int StockID { get; set; }

    [Display(Name = "Лекарство")]
    public int MedicineID { get; set; }

    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Display(Name = "Дата поступления")]
    [DataType(DataType.Date)]
    public DateTime ReceiptDate { get; set; }

    public Medicine? Medicine { get; set; }
}
