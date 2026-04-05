using Laba4.Models;

namespace Laba4.Middleware;

public class DbInitializerMiddleware
{
    private readonly RequestDelegate _next;

    public DbInitializerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PharmacyContext>();
            DbInitializer.Initialize(db);
        }

        await _next(context);
    }
}

public static class DbInitializerMiddlewareExtensions
{
    public static IApplicationBuilder UseDbInitializer(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<DbInitializerMiddleware>();
    }
}
