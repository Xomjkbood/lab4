using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laba4.Controllers;

public class CategoriesController : Controller
{
    private readonly PharmacyContext _context;

    public CategoriesController(PharmacyContext context)
    {
        _context = context;
    }

    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Index()
    {
        var categories = _context.Categories.OrderBy(c => c.Name).ToList();
        return View(categories);
    }
}
