using Laba4.Controllers;
using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Laba4.Tests.Controllers;

public class SalesControllerTests
{
    private SalesController CreateController(string dbName) =>
        new SalesController(TestDbContextFactory.Create($"Sales_{dbName}"));

    [Fact]
    public void Index_ReturnsViewResult_WithAllSales()
    {
        var controller = CreateController(nameof(Index_ReturnsViewResult_WithAllSales));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model);
        Assert.Equal(3, model.Count());
    }

    [Fact]
    public void Index_SalesSortedByDateDescending()
    {
        var controller = CreateController(nameof(Index_SalesSortedByDateDescending));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model).ToList();
        for (int i = 1; i < model.Count; i++)
            Assert.True(model[i - 1].Date >= model[i].Date);
    }

    [Fact]
    public void Index_IncludesMedicineNavigationProperty()
    {
        var controller = CreateController(nameof(Index_IncludesMedicineNavigationProperty));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model);
        Assert.All(model, s => Assert.NotNull(s.Medicine));
    }

    [Fact]
    public void Revenue_DefaultsToToday_WhenDateIsNull()
    {
        var controller = CreateController(nameof(Revenue_DefaultsToToday_WhenDateIsNull));

        var result = controller.Revenue(null);

        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(DateTime.Today, viewResult.ViewData["SelectedDate"]);
    }

    [Fact]
    public void Revenue_FiltersCorrectly_ForToday()
    {
        var controller = CreateController(nameof(Revenue_FiltersCorrectly_ForToday));

        var result = controller.Revenue(DateTime.Today);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model).ToList();
        // Сегодня: ЧЕК-00001 и ЧЕК-00002
        Assert.Equal(2, model.Count);
        Assert.All(model, s => Assert.Equal(DateTime.Today, s.Date.Date));
    }

    [Fact]
    public void Revenue_CalculatesTotalAmountCorrectly()
    {
        var controller = CreateController(nameof(Revenue_CalculatesTotalAmountCorrectly));

        var result = controller.Revenue(DateTime.Today);

        var viewResult = Assert.IsType<ViewResult>(result);
        // 300 + 50 = 350
        Assert.Equal(350m, viewResult.ViewData["TotalAmount"]);
    }

    [Fact]
    public void Revenue_ReturnsEmptyModel_ForDateWithNoSales()
    {
        var controller = CreateController(nameof(Revenue_ReturnsEmptyModel_ForDateWithNoSales));

        var result = controller.Revenue(DateTime.Today.AddDays(-99));

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model);
        Assert.Empty(model);
        Assert.Equal(0m, viewResult.ViewData["TotalAmount"]);
    }

    [Fact]
    public void Revenue_FiltersCorrectly_ForPreviousDay()
    {
        var controller = CreateController(nameof(Revenue_FiltersCorrectly_ForPreviousDay));

        var result = controller.Revenue(DateTime.Today.AddDays(-1));

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Sale>>(viewResult.Model).ToList();
        Assert.Single(model);
        Assert.Equal("ЧЕК-00003", model[0].Receipt);
        Assert.Equal(600m, viewResult.ViewData["TotalAmount"]);
    }
}
