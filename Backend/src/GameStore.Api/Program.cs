using System.ComponentModel.DataAnnotations;
using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var app = builder.Build();

// Constants
const string GetGameEndpointName = "GetGame";

// Seeded data in memory
// Use hard-coded GUIDs to stabilize *.http tests
List<Genre> genres =
[
    new Genre
    {
        Id = new Guid("a1b2c3d4-0001-4000-8000-000000000001"),
        Name = "Action-adventure"
    },
    new Genre
    {
        Id = new Guid("a1b2c3d4-0001-4000-8000-000000000002"),
        Name = "Beat 'em up"
    },
    new Genre
    {
        Id = new Guid("a1b2c3d4-0001-4000-8000-000000000003"),
        Name = "Action role-playing"
    },
    new Genre
    {
        Id = new Guid("a1b2c3d4-0001-4000-8000-000000000004"),
        Name = "Turn-based strategy"
    }
];

List<Game> games =
[
    new Game
    {
        Id = new Guid("a1b2c3d4-0002-4000-8000-000000000001"),
        Name = "God of War",
        Genre = genres[0],
        Price = 59.99m,
        ReleaseDate = new DateOnly(2018, 4, 20),
        Description = "Kratos and his son travel the Norse realms."
    },
    new Game
    {
        Id = new Guid("a1b2c3d4-0002-4000-8000-000000000002"),
        Name = "Streets of Rage 4",
        Genre = genres[1],
        Price = 19.99m,
        ReleaseDate = new DateOnly(2020, 4, 30),
        Description = "A classic side-scrolling brawler returns."
    },
    new Game
    {
        Id = new Guid("a1b2c3d4-0002-4000-8000-000000000003"),
        Name = "Final Fantasy VII Rebirth",
        Genre = genres[2],
        Price = 59.99m,
        ReleaseDate = new DateOnly(2024, 2, 29),
        Description = "Cloud and his allies explore the wider world."
    }
];

// GET /games
app.MapGet("/games", () => games.Select(game => new GameSummaryDto(
    game.Id, 
    game.Name, 
    game.Genre.Name, 
    game.Price, 
    game.ReleaseDate))
).WithName("GetGames");

// GET /games/{id}
app.MapGet("/games/{id}", (Guid id) =>
{
  var game = games.Find(game => game.Id == id);
  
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
    var genre = genres.Find(genre => genre.Id == gameDto.GenreId);

    if(genre is null)
    {
        return Results.BadRequest($"Genre with id {gameDto.GenreId} does not exist.");
    }

    var game = new Game
    {
        Id = Guid.NewGuid(),
        Name = gameDto.Name,
        Genre = genre,
        Price = gameDto.Price,
        ReleaseDate = gameDto.ReleaseDate,
        Description = gameDto.Description
    };

    games.Add(game);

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
    var existingGame = games.Find(game => game.Id == id);

    if (existingGame is null)
    {
        return Results.NotFound();
    }

    var genre = genres.Find(genre => genre.Id == gameDto.GenreId);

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
    games.RemoveAll(game => game.Id == id);

    return Results.NoContent();
});

// GET /genres
app.MapGet("/genres", () => genres.Select(genre => new GenreDto(genre.Id, genre.Name)));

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
