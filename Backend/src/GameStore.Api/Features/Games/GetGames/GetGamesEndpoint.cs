using GameStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Features.Games.GetGames;

public static class GetGamesEndpoint
{
    public static void MapGetGames(this IEndpointRouteBuilder app)
    {
        // GET /games
        // Include composite Genre relation
        app.MapGet("/", async (GameStoreContext dbContext) => 
            await dbContext.Games
                .Include(game => game.Genre)
                .Select(game => new GameSummaryDto(
                    game.Id, 
                    game.Name, 
                    game.Genre!.Name,   // Null-forgiven. Expect genre to always be assigned
                    game.Price, 
                    game.ReleaseDate))
                .AsNoTracking()
                .ToListAsync()
        );
    }
}
