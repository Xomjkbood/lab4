using Laba4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laba4.Controllers;

public class MedicinesController : Controller
{
    private readonly PharmacyContext _context;

    public MedicinesController(PharmacyContext context)
    {
        _context = context;
    }

    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Index()
    {
        var medicines = _context.Medicines
            .Include(m => m.Category)
            .Include(m => m.Manufacturer)
            .OrderBy(m => m.Name)
            .ToList();
        return View(medicines);
    }

    // Лекарства с истекающим сроком годности (в течение 30 дней или уже истёкшие)
    [ResponseCache(CacheProfileName = "Default")]
    public IActionResult Expiring()
    {
        var threshold = DateTime.Today.AddDays(30);
        var medicines = _context.Medicines
            .Include(m => m.Category)
            .Include(m => m.Manufacturer)
            .Where(m => m.ExpiryDate <= threshold)
            .OrderBy(m => m.ExpiryDate)
            .ToList();
        return View(medicines);
    }

    // Аналоги лекарства по категории
    public IActionResult Analogs(int id)
    {
        var medicine = _context.Medicines
            .Include(m => m.Category)
            .FirstOrDefault(m => m.MedicineID == id);

        if (medicine == null)
            return NotFound();

        var analogs = _context.Medicines
            .Include(m => m.Category)
            .Include(m => m.Manufacturer)
            .Where(m => m.CategoryID == medicine.CategoryID && m.MedicineID != id)
            .OrderBy(m => m.Name)
            .ToList();

        ViewBag.SourceMedicine = medicine;
        return View(analogs);
    }
}
