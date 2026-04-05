using Microsoft.EntityFrameworkCore;

namespace Laba4.Models;

public class PharmacyContext : DbContext
{
    public PharmacyContext(DbContextOptions<PharmacyContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Sale> Sales { get; set; }
}
