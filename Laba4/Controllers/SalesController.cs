using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laba4.Controllers;

public class SalesController : Controller
{
    private readonly PharmacyContext _context;

    public SalesController(PharmacyContext context)
    {
        _context = context;
    }

    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Index()
    {
        var sales = _context.Sales
            .Include(s => s.Medicine)
            .OrderByDescending(s => s.Date)
            .ToList();
        return View(sales);
    }

    // Отчёт по выручке за выбранный день
    public IActionResult Revenue(DateTime? date)
    {
        var selectedDate = date?.Date ?? DateTime.Today;

        var sales = _context.Sales
            .Include(s => s.Medicine)
            .Where(s => s.Date.Date == selectedDate)
            .OrderBy(s => s.Receipt)
            .ToList();

        ViewBag.SelectedDate = selectedDate;
        ViewBag.TotalAmount = sales.Sum(s => s.Amount);
        return View(sales);
    }
}
