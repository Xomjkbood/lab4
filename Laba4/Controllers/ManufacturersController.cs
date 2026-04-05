using Laba4.Models;
using Microsoft.AspNetCore.Mvc;

namespace Laba4.Controllers;

public class ManufacturersController : Controller
{
    private readonly PharmacyContext _context;

    public ManufacturersController(PharmacyContext context)
    {
        _context = context;
    }

    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Index()
    {
        var manufacturers = _context.Manufacturers.OrderBy(m => m.Name).ToList();
        return View(manufacturers);
    }
}
