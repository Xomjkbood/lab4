using Laba4.Middleware;
using Laba4.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Строка подключения к MySQL
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

// Внедрение зависимости для доступа к БД через EF Core (Pomelo MySQL)
builder.Services.AddDbContext<PharmacyContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Кэширование ответов
builder.Services.AddResponseCaching();

// MVC с именованным профилем кэширования (2*N + 240 = 244 сек, N=2)
builder.Services.AddControllersWithViews(options =>
{
    options.CacheProfiles.Add("Default", new Microsoft.AspNetCore.Mvc.CacheProfile
    {
        Duration = 244,
        Location = Microsoft.AspNetCore.Mvc.ResponseCacheLocation.Any
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseResponseCaching();
app.UseRouting();

app.UseAuthorization();

// Middleware инициализации базы данных тестовыми данными
app.UseDbInitializer();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
