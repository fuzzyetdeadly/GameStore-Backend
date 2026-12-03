using System.ComponentModel.DataAnnotations;
using GameStore.Api.Data;
using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var app = builder.Build();

// Constants
const string GetGameEndpointName = "GetGame";

// Initialize data
GameStoreData data = new();

// GET /games
app.MapGet("/games", () => data.GetGames()
    .Select(game => new GameSummaryDto(
        game.Id, 
        game.Name, 
        game.Genre.Name, 
        game.Price, 
        game.ReleaseDate))
    ).WithName("GetGames");

// GET /games/{id}
app.MapGet("/games/{id}", (Guid id) =>
{
  var game = data.GetGame(id);
  
  return game is null ? Results.NotFound() : Results.Ok(
        new GameDetailsDto(
            game.Id, 
            game.Name, 
            game.Genre.Id, 
            game.Price, 
            game.ReleaseDate, 
            game.Description)
    );
}).WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games", (CreateGameDto gameDto) =>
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
        Price = gameDto.Price,
        ReleaseDate = gameDto.ReleaseDate,
        Description = gameDto.Description
    };

    data.AddGame(game);

    return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, 
        new GameDetailsDto(
            game.Id, 
            game.Name, 
            game.Genre.Id, 
            game.Price, 
            game.ReleaseDate, 
            game.Description)
        );
});

// PUT /games/{id}
app.MapPut("/games/{id}", (Guid id, UpdateGameDto gameDto) =>
{
    var existingGame = data.GetGame(id);

    if (existingGame is null)
    {
        return Results.NotFound();
    }

    var genre = data.GetGenre(gameDto.GenreId);

    if(genre is null)
    {
        return Results.BadRequest($"Genre with id {gameDto.GenreId} does not exist.");
    }

    // Note: this isn't concurrency safe.
    // For production ready code, should use a DB with concurrency control (for later)
    existingGame.Name = gameDto.Name;
    existingGame.Genre = genre;
    existingGame.Price = gameDto.Price;
    existingGame.ReleaseDate = gameDto.ReleaseDate;
    existingGame.Description = gameDto.Description;

    return Results.NoContent();
});

// DELETE /games/{id}
app.MapDelete("/games/{id}", (Guid id) =>
{
    // Expectation of delete endpoint is that it shouldn't exist after deletion
    // Therefore, an exists check isn't necessary
    data.RemoveGame(id);

    return Results.NoContent();
});

// GET /genres
app.MapGet("/genres", () => data.GetGenres().Select(genre => new GenreDto(genre.Id, genre.Name)));

app.Run();

// Records (temp)
public record GameDetailsDto(Guid Id, string Name, Guid GenreId, decimal Price, DateOnly ReleaseDate, string Description);
public record GameSummaryDto(Guid Id, string Name, string Genre, decimal Price, DateOnly ReleaseDate);
public record CreateGameDto(
    [Required][StringLength(50)]string Name, 
    Guid GenreId, 
    [Range(1, 100)]decimal Price, 
    DateOnly ReleaseDate, 
    [Required][StringLength(500)]string Description);
public record UpdateGameDto(
    [Required][StringLength(50)]string Name, 
    Guid GenreId, 
    [Range(1, 100)]decimal Price, 
    DateOnly ReleaseDate, 
    [Required][StringLength(500)]string Description);    
public record GenreDto(Guid Id, string Name);
