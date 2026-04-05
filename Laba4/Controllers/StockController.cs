using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laba4.Controllers;

public class StockController : Controller
{
    private readonly PharmacyContext _context;

    public StockController(PharmacyContext context)
    {
        _context = context;
    }

    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Index()
    {
        var stock = _context.Stocks
            .Include(s => s.Medicine)
            .OrderByDescending(s => s.ReceiptDate)
            .ToList();
        return View(stock);
    }
}
