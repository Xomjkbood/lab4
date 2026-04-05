using Laba4.Models;
using Microsoft.EntityFrameworkCore;

namespace Laba4.Tests;

/// <summary>
/// Создаёт изолированный InMemory-контекст с тестовыми данными для каждого теста.
/// </summary>
public static class TestDbContextFactory
{
    public static PharmacyContext Create(string dbName)
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        var context = new PharmacyContext(options);
        Seed(context);
        return context;
    }

    private static void Seed(PharmacyContext db)
    {
        var catA = new Category { CategoryID = 1, Name = "Антибиотики", Description = "Антибактериальные" };
        var catB = new Category { CategoryID = 2, Name = "Анальгетики", Description = "Обезболивающие" };
        db.Categories.AddRange(catA, catB);

        var mfr1 = new Manufacturer { ManufacturerID = 1, Name = "Байер", Country = "Германия", Address = "Берлин" };
        var mfr2 = new Manufacturer { ManufacturerID = 2, Name = "Пфайзер", Country = "США", Address = "Нью-Йорк" };
        db.Manufacturers.AddRange(mfr1, mfr2);

        var today = DateTime.Today;
        db.Medicines.AddRange(
            new Medicine
            {
                MedicineID = 1, Name = "Амоксициллин",
                CategoryID = 1, ManufacturerID = 1,
                Dosage = "500мг", Price = 150m,
                ExpiryDate = today.AddDays(180),
                RequiresPrescription = true,
                Category = catA, Manufacturer = mfr1
            },
            new Medicine
            {
                MedicineID = 2, Name = "Парацетамол",
                CategoryID = 2, ManufacturerID = 2,
                Dosage = "500мг", Price = 50m,
                ExpiryDate = today.AddDays(10),   // истекает через 10 дней
                RequiresPrescription = false,
                Category = catB, Manufacturer = mfr2
            },
            new Medicine
            {
                MedicineID = 3, Name = "Ципрофлоксацин",
                CategoryID = 1, ManufacturerID = 1,
                Dosage = "250мг", Price = 200m,
                ExpiryDate = today.AddDays(-5),   // уже истёк
                RequiresPrescription = true,
                Category = catA, Manufacturer = mfr1
            },
            new Medicine
            {
                MedicineID = 4, Name = "Ибупрофен",
                CategoryID = 2, ManufacturerID = 2,
                Dosage = "200мг", Price = 70m,
                ExpiryDate = today.AddDays(365),
                RequiresPrescription = false,
                Category = catB, Manufacturer = mfr2
            }
        );

        db.Stocks.AddRange(
            new Stock { StockID = 1, MedicineID = 1, Quantity = 100, ReceiptDate = today.AddDays(-30) },
            new Stock { StockID = 2, MedicineID = 2, Quantity = 50,  ReceiptDate = today.AddDays(-10) }
        );

        db.Sales.AddRange(
            new Sale { SaleID = 1, Date = today, Receipt = "ЧЕК-00001", MedicineID = 1, Quantity = 2, Amount = 300m, Pharmacist = "Иванова А.В." },
            new Sale { SaleID = 2, Date = today, Receipt = "ЧЕК-00002", MedicineID = 2, Quantity = 1, Amount = 50m,  Pharmacist = "Петров С.Н." },
            new Sale { SaleID = 3, Date = today.AddDays(-1), Receipt = "ЧЕК-00003", MedicineID = 3, Quantity = 3, Amount = 600m, Pharmacist = "Иванова А.В." }
        );

        db.SaveChanges();
    }
}
