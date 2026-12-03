using GameStore.Api.Data;

namespace GameStore.Api.Features.Games.DeleteGame;

public static class DeleteGameEndpoint
{
    public static void MapDeleteGame(this IEndpointRouteBuilder app, GameStoreData data)
    {
        // DELETE /games/{id}
        app.MapDelete("/games/{id}", (Guid id) =>
        {
            // Expectation of delete endpoint is that it shouldn't exist after deletion
            // Therefore, an exists check isn't necessary
            data.RemoveGame(id);

            return Results.NoContent();
        });
    }
}
