using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DatabaseExtensions
{
    public static void InitializeDb(this WebApplication app)
    {
        // Auto-migrate Db on startup
        // Note: not recommended for prod, where multiple app instances may be started
        // Better to have dedicated app to handle migrations, then have apps assume 
        // Db is up to date.
        app.MigrateDb();
        app.SeedDb();
    }

    private static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        context.Database.Migrate();
    }

    private static void SeedDb(this WebApplication app)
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

            context.SaveChanges();
        }
    }
}
