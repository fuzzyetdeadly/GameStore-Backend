using GameStore.Api.Data;

namespace GameStore.Api.Features.Games.GetGames;

public static class GetGamesEndpoint
{
    public static void MapGetGames(this IEndpointRouteBuilder app)
    {
        // GET /games
        app.MapGet("/", (GameStoreData data) => data.GetGames()
            .Select(game => new GameSummaryDto(
                game.Id, 
                game.Name, 
                game.Genre!.Name,   // Null-forgiven. Expect genre to always be assigned
                game.Price, 
                game.ReleaseDate))
            );
    }
}
