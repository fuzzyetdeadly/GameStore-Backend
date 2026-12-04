using GameStore.Api.Data;

namespace GameStore.Api.Features.Games.DeleteGame;

public static class DeleteGameEndpoint
{
    public static void MapDeleteGame(this IEndpointRouteBuilder app)
    {
        // DELETE /games/{id}
        app.MapDelete("/{id}", (Guid id, GameStoreData data) =>
        {
            // Expectation of delete endpoint is that it shouldn't exist after deletion
            // Therefore, an exists check isn't necessary
            data.RemoveGame(id);

            return Results.NoContent();
        });
    }
}
