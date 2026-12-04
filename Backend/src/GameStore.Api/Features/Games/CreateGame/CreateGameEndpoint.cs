using GameStore.Api.Data;
using GameStore.Api.Features.Games.Constants;
using GameStore.Api.Models;

namespace GameStore.Api.Features.Games.CreateGame;

public static class CreateGameEndpoint
{
    public static void MapCreateGame(this IEndpointRouteBuilder app)
    {
        // POST /games
        app.MapPost("/", (CreateGameDto gameDto, GameStoreData data, GameDataLogger logger) =>
        {
            // Check for existing genre
            var genre = data.GetGenre(gameDto.GenreId);

            if(genre is null)
            {
                return Results.BadRequest($"Genre with id {gameDto.GenreId} does not exist.");
            }

            var game = new Game
            {
                Name = gameDto.Name,
                Genre = genre,
                GenreId = genre.Id,
                Price = gameDto.Price,
                ReleaseDate = gameDto.ReleaseDate,
                Description = gameDto.Description
            };

            data.AddGame(game);

            // Log all games
            logger.PrintGames();

            return Results.CreatedAtRoute(EndpointNames.GetGame, new { id = game.Id }, 
                new GameDetailsDto(
                    game.Id, 
                    game.Name, 
                    game.Genre.Id, 
                    game.Price, 
                    game.ReleaseDate, 
                    game.Description)
                );
        });
    }
}
