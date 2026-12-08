using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DatabaseExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        GameStoreContext context = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        context.Database.Migrate();
    }
}
