using Laba4.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Laba4.Tests.Models;

public class DbInitializerTests
{
    private PharmacyContext CreateEmptyContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<PharmacyContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new PharmacyContext(options);
    }

    [Fact]
    public void Initialize_PopulatesAllTables()
    {
        using var db = CreateEmptyContext(nameof(Initialize_PopulatesAllTables));

        DbInitializer.Initialize(db);

        Assert.NotEmpty(db.Categories);
        Assert.NotEmpty(db.Manufacturers);
        Assert.NotEmpty(db.Medicines);
        Assert.NotEmpty(db.Stocks);
        Assert.NotEmpty(db.Sales);
    }

    [Fact]
    public void Initialize_IsIdempotent_DoesNotDuplicateData()
    {
        using var db = CreateEmptyContext(nameof(Initialize_IsIdempotent_DoesNotDuplicateData));

        DbInitializer.Initialize(db);
        int categoriesAfterFirst = db.Categories.Count();

        DbInitializer.Initialize(db);
        int categoriesAfterSecond = db.Categories.Count();

        Assert.Equal(categoriesAfterFirst, categoriesAfterSecond);
    }

    [Fact]
    public void Initialize_Creates10Categories()
    {
        using var db = CreateEmptyContext(nameof(Initialize_Creates10Categories));

        DbInitializer.Initialize(db);

        Assert.Equal(10, db.Categories.Count());
    }

    [Fact]
    public void Initialize_Creates10Manufacturers()
    {
        using var db = CreateEmptyContext(nameof(Initialize_Creates10Manufacturers));

        DbInitializer.Initialize(db);

        Assert.Equal(10, db.Manufacturers.Count());
    }

    [Fact]
    public void Initialize_Creates50Medicines()
    {
        using var db = CreateEmptyContext(nameof(Initialize_Creates50Medicines));

        DbInitializer.Initialize(db);

        Assert.Equal(50, db.Medicines.Count());
    }

    [Fact]
    public void Initialize_Creates100StockRecords()
    {
        using var db = CreateEmptyContext(nameof(Initialize_Creates100StockRecords));

        DbInitializer.Initialize(db);

        Assert.Equal(100, db.Stocks.Count());
    }

    [Fact]
    public void Initialize_Creates200Sales()
    {
        using var db = CreateEmptyContext(nameof(Initialize_Creates200Sales));

        DbInitializer.Initialize(db);

        Assert.Equal(200, db.Sales.Count());
    }

    [Fact]
    public void Initialize_AllMedicines_HaveValidForeignKeys()
    {
        using var db = CreateEmptyContext(nameof(Initialize_AllMedicines_HaveValidForeignKeys));

        DbInitializer.Initialize(db);

        var categoryIds = db.Categories.Select(c => c.CategoryID).ToHashSet();
        var manufacturerIds = db.Manufacturers.Select(m => m.ManufacturerID).ToHashSet();

        Assert.All(db.Medicines, m =>
        {
            Assert.Contains(m.CategoryID, categoryIds);
            Assert.Contains(m.ManufacturerID, manufacturerIds);
        });
    }

    [Fact]
    public void Initialize_AllMedicines_HavePositivePrice()
    {
        using var db = CreateEmptyContext(nameof(Initialize_AllMedicines_HavePositivePrice));

        DbInitializer.Initialize(db);

        Assert.All(db.Medicines, m => Assert.True(m.Price > 0));
    }

    [Fact]
    public void Initialize_AllStocks_HavePositiveQuantity()
    {
        using var db = CreateEmptyContext(nameof(Initialize_AllStocks_HavePositiveQuantity));

        DbInitializer.Initialize(db);

        Assert.All(db.Stocks, s => Assert.True(s.Quantity > 0));
    }

    [Fact]
    public void Initialize_AllSales_HavePositiveAmount()
    {
        using var db = CreateEmptyContext(nameof(Initialize_AllSales_HavePositiveAmount));

        DbInitializer.Initialize(db);

        Assert.All(db.Sales, s => Assert.True(s.Amount > 0));
    }
}
