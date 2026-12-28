using GameStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Features.Games.GetGames;

public static class GetGamesEndpoint
{
    public static void MapGetGames(this IEndpointRouteBuilder app)
    {
        // GET /games
        // Include composite Genre relation
        app.MapGet("/", async (
            GameStoreContext dbContext,
            [AsParameters] GetGamesDto request) =>
        {
            var skipCount = (request.PageNumber - 1) * request.PageSize;

            // Filter games by name (if any)
            // EF.Functions is a way to access functions supported by the db provider
            // Depending on the provider, different functions may be available
            var filteredGames = dbContext.Games
                .Where(game => 
                    string.IsNullOrEmpty(request.Name) || 
                    EF.Functions.Like(game.Name, $"%{request.Name}%"));

            // Query results from filtered games
            var gamesOnPage = await filteredGames
                .OrderBy(game => game.Name)
                .Skip(skipCount)
                .Take(request.PageSize)
                .Include(game => game.Genre)
                .Select(game => new GameSummaryDto(
                    game.Id, 
                    game.Name, 
                    game.Genre!.Name,   // Null-forgiven. Expect genre to always be assigned
                    game.Price, 
                    game.ReleaseDate,
                    game.ImageUri,
                    game.LastUpdatedBy))
                .AsNoTracking()
                .ToListAsync();

            var totalGames = await filteredGames.CountAsync();

            // Page may be fractional, so double cast is needed
            // Cast back to integer after Math op, as int is required by Dto
            var totalPages = (int)Math.Ceiling(totalGames / (double)request.PageSize);

            return new GamesPageDto(totalPages, gamesOnPage);    
        })
        .AllowAnonymous();
    }
}
