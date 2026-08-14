using Microsoft.EntityFrameworkCore;
using ProductSaleApi.Persistence;

namespace ProductSaleApi.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations on startup so a fresh clone only needs
    /// "dotnet run" - no manual "database update" step.
    /// </summary>
    public static async Task<WebApplication> ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

        try
        {
            await dbContext.Database.MigrateAsync();
            logger.LogInformation("Database is up to date.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database migration failed. Check the 'Default' connection string.");
            throw;
        }

        return app;
    }
}
