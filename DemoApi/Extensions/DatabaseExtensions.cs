using DemoApi.Data;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDemoDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    public static WebApplication InitializeDemoDatabase(
        this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        db.Database.EnsureCreated();

        return app;
    }
}
