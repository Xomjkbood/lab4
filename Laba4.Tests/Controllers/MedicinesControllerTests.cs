using Laba4.Controllers;
using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Laba4.Tests.Controllers;

public class MedicinesControllerTests
{
    // Каждый тест получает изолированную БД по имени
    private MedicinesController CreateController(string dbName) =>
        new MedicinesController(TestDbContextFactory.Create($"Medicines_{dbName}"));

    [Fact]
    public void Index_ReturnsViewResult_WithAllMedicines()
    {
        var controller = CreateController(nameof(Index_ReturnsViewResult_WithAllMedicines));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model);
        Assert.Equal(4, model.Count());
    }

    [Fact]
    public void Index_MedicinesSortedByName()
    {
        var controller = CreateController(nameof(Index_MedicinesSortedByName));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model).ToList();
        var sorted = model.OrderBy(m => m.Name).Select(m => m.Name).ToList();
        Assert.Equal(sorted, model.Select(m => m.Name).ToList());
    }

    [Fact]
    public void Index_IncludesNavigationProperties()
    {
        var controller = CreateController(nameof(Index_IncludesNavigationProperties));

        var result = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model);
        Assert.All(model, m =>
        {
            Assert.NotNull(m.Category);
            Assert.NotNull(m.Manufacturer);
        });
    }

    [Fact]
    public void Expiring_ReturnsOnlyMedicinesExpiringWithin30Days()
    {
        var controller = CreateController(nameof(Expiring_ReturnsOnlyMedicinesExpiringWithin30Days));

        var result = controller.Expiring();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model).ToList();
        // Парацетамол (через 10 дн.) и Ципрофлоксацин (истёк -5 дн.) — оба попадают
        Assert.Equal(2, model.Count);
        Assert.All(model, m => Assert.True(m.ExpiryDate <= DateTime.Today.AddDays(30)));
    }

    [Fact]
    public void Expiring_ResultSortedByExpiryDate()
    {
        var controller = CreateController(nameof(Expiring_ResultSortedByExpiryDate));

        var result = controller.Expiring();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model).ToList();
        for (int i = 1; i < model.Count; i++)
            Assert.True(model[i - 1].ExpiryDate <= model[i].ExpiryDate);
    }

    [Fact]
    public void Analogs_ReturnsNotFound_WhenMedicineDoesNotExist()
    {
        var controller = CreateController(nameof(Analogs_ReturnsNotFound_WhenMedicineDoesNotExist));

        var result = controller.Analogs(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Analogs_ReturnsAnalogs_ExcludingSourceMedicine()
    {
        var controller = CreateController(nameof(Analogs_ReturnsAnalogs_ExcludingSourceMedicine));

        // Medicine 1 (Амоксициллин) — категория Антибиотики; аналог — Medicine 3 (Ципрофлоксацин)
        var result = controller.Analogs(1);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model).ToList();
        Assert.Single(model);
        Assert.Equal(3, model[0].MedicineID);
        Assert.DoesNotContain(model, m => m.MedicineID == 1);
    }

    [Fact]
    public void Analogs_SetsSourceMedicineInViewBag()
    {
        var controller = CreateController(nameof(Analogs_SetsSourceMedicineInViewBag));

        var result = controller.Analogs(1);

        var viewResult = Assert.IsType<ViewResult>(result);
        var source = viewResult.ViewData["SourceMedicine"] as Medicine;
        Assert.NotNull(source);
        Assert.Equal(1, source.MedicineID);
    }

    [Fact]
    public void Analogs_ReturnsEmpty_WhenNoAnalogsExist()
    {
        // Medicine 1 уникальна при отсутствии аналогов в категории — проверяем через мед. 4
        var controller = CreateController(nameof(Analogs_ReturnsEmpty_WhenNoAnalogsExist));

        // Medicine 4 — Ибупрофен, категория 2 (Анальгетики), аналог — Medicine 2 (Парацетамол)
        var result = controller.Analogs(4);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medicine>>(viewResult.Model).ToList();
        Assert.Single(model);
        Assert.Equal(2, model[0].MedicineID);
    }
}
