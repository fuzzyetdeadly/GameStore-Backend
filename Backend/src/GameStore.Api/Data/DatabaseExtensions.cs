using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DatabaseExtensions
{
    public static async Task InitializeDbAsync(this WebApplication app)
    {
        // Auto-migrate Db on startup
        // Note: not recommended for prod, where multiple app instances may be started
        // Better to have dedicated app to handle migrations, then have apps assume 
        // Db is up to date.
        await app.MigrateDbAsync();
        await app.SeedDbAsync();

        app.Logger.LogInformation(18, "Initialize Db successful!");
    }

    private static async Task MigrateDbAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        await context.Database.MigrateAsync();
    }

    private static async Task SeedDbAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        if(!context.Genres.Any())
        {
            context.Genres.AddRange(
                new Genre{ Name = "Action-adventure" },
                new Genre{ Name = "Beat 'em up" },
                new Genre{ Name = "Action role-playing" },
                new Genre{ Name = "Turn-based strategy" }
            );

            await context.SaveChangesAsync();
        }
    }
}
