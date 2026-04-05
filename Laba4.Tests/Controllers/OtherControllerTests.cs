using Laba4.Controllers;
using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Laba4.Tests.Controllers;

public class CategoriesControllerTests
{
    private CategoriesController CreateController(string dbName) =>
        new CategoriesController(TestDbContextFactory.Create($"Categories_{dbName}"));

    [Fact]
    public void Index_ReturnsViewResult_WithAllCategories()
    {
        var controller = CreateController(nameof(Index_ReturnsViewResult_WithAllCategories));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Category>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public void Index_CategoriesSortedByName()
    {
        var controller = CreateController(nameof(Index_CategoriesSortedByName));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Category>>(viewResult.Model).ToList();
        var sorted = model.OrderBy(c => c.Name).Select(c => c.Name).ToList();
        Assert.Equal(sorted, model.Select(c => c.Name).ToList());
    }

    [Fact]
    public void Index_ReturnsCategories_WithName()
    {
        var controller = CreateController(nameof(Index_ReturnsCategories_WithName));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Category>>(viewResult.Model);
        Assert.All(model, c => Assert.False(string.IsNullOrEmpty(c.Name)));
    }
}

public class ManufacturersControllerTests
{
    private ManufacturersController CreateController(string dbName) =>
        new ManufacturersController(TestDbContextFactory.Create($"Manufacturers_{dbName}"));

    [Fact]
    public void Index_ReturnsViewResult_WithAllManufacturers()
    {
        var controller = CreateController(nameof(Index_ReturnsViewResult_WithAllManufacturers));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Manufacturer>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public void Index_ManufacturersSortedByName()
    {
        var controller = CreateController(nameof(Index_ManufacturersSortedByName));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Manufacturer>>(viewResult.Model).ToList();
        var sorted = model.OrderBy(m => m.Name).Select(m => m.Name).ToList();
        Assert.Equal(sorted, model.Select(m => m.Name).ToList());
    }

    [Fact]
    public void Index_ReturnsManufacturers_WithCountry()
    {
        var controller = CreateController(nameof(Index_ReturnsManufacturers_WithCountry));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Manufacturer>>(viewResult.Model);
        Assert.All(model, m => Assert.False(string.IsNullOrEmpty(m.Country)));
    }
}

public class StockControllerTests
{
    private StockController CreateController(string dbName) =>
        new StockController(TestDbContextFactory.Create($"Stock_{dbName}"));

    [Fact]
    public void Index_ReturnsViewResult_WithAllStockRecords()
    {
        var controller = CreateController(nameof(Index_ReturnsViewResult_WithAllStockRecords));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Stock>>(viewResult.Model);
        Assert.Equal(2, model.Count());
    }

    [Fact]
    public void Index_IncludesMedicineNavigationProperty()
    {
        var controller = CreateController(nameof(Index_IncludesMedicineNavigationProperty));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Stock>>(viewResult.Model);
        Assert.All(model, s => Assert.NotNull(s.Medicine));
    }

    [Fact]
    public void Index_StockSortedByReceiptDateDescending()
    {
        var controller = CreateController(nameof(Index_StockSortedByReceiptDateDescending));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Stock>>(viewResult.Model).ToList();
        for (int i = 1; i < model.Count; i++)
            Assert.True(model[i - 1].ReceiptDate >= model[i].ReceiptDate);
    }
}
