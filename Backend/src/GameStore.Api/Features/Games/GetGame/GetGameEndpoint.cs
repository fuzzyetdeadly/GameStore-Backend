using System.Diagnostics;
using GameStore.Api.Data;
using GameStore.Api.Features.Games.Constants;
using GameStore.Api.Models;
using Microsoft.Data.Sqlite;

namespace GameStore.Api.Features.Games.GetGame;

public static class GetGameEndpoint
{
    public static void MapGetGame(this IEndpointRouteBuilder app)
    {
        // GET /games/{id}
        app.MapGet("/{id}", async (
            Guid id, 
            GameStoreContext dbContext,
            ILogger<Program> logger) =>
        {
            try
            {
                Game? game = await FindGameAsync(id, dbContext);

                return game is null ? Results.NotFound() : Results.Ok(
                    new GameDetailsDto(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate,
                        game.Description)
                    );
            }
            catch(Exception ex)
            {
                var traceId = Activity.Current?.TraceId;

                // Log proper error message with trace id
                logger.LogError(ex, 
                    "Could not process a request on machine {MachineName}. TraceId: {TraceId}",
                    Environment.MachineName, traceId);

                // Return explicit problem details to client
                return Results.Problem(
                    title: "An error occurred while processing your request",
                    statusCode: StatusCodes.Status500InternalServerError,
                    extensions: new Dictionary<string, object?>()
                    {
                        {"traceId", traceId.ToString()}
                    }
                );
            }
        }).WithName(EndpointNames.GetGame);
    }

    private static async Task<Game?> FindGameAsync(Guid id, GameStoreContext dbContext)
    {
        throw new SqliteException("Database is unreachable", 14);

        return await dbContext.Games.FindAsync(id);
    }
}
