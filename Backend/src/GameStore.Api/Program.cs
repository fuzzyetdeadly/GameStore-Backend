using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var app = builder.Build();

// Constants
const string GetGameEndpointName = "GetGame";

// Seeded data in memory
List<Game> games = SeedGames();

// GET /games
app.MapGet("/games", () => games);

// GET /games/{id}
app.MapGet("/games/{id}", (Guid id) =>
{
  Game? game = games.Find(game => game.Id == id);
  
  return game is not null ? Results.Ok(game) : Results.NotFound();
}).WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games", (Game game) =>
{
    game.Id = Guid.NewGuid();

    games.Add(game);

    return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
});

// PUT /games/{id}
app.MapPut("/games/{id}", (Guid id, Game updatedGame) =>
{
    Game? existingGame = games.Find(game => game.Id == id);

    if (existingGame is null)
    {
        return Results.NotFound();
    }

    // Note: this isn't concurrency safe.
    // For production ready code, should use a db with concurrency control (for later)
    existingGame.Name = updatedGame.Name;
    existingGame.Genre = updatedGame.Genre;
    existingGame.Price = updatedGame.Price;
    existingGame.ReleaseDate = updatedGame.ReleaseDate;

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

app.Run();

// Helper method to seed games
static List<Game> SeedGames() =>
[
    new Game
    {
        Id = Guid.NewGuid(),
        Name = "God of War",
        Genre = "Action-adventure",
        Price = 59.99m,
        ReleaseDate = new DateOnly(2018, 4, 20)
    },
    new Game
    {
        Id = Guid.NewGuid(),
        Name = "Streets of Rage 4",
        Genre = "Beat 'em up",
        Price = 19.99m,
        ReleaseDate = new DateOnly(2020, 4, 30)
    },
    new Game
    {
        Id = Guid.NewGuid(),
        Name = "Final Fantasy VII Rebirth",
        Genre = "Action role-playing",
        Price = 59.99m,
        ReleaseDate = new DateOnly(2024, 2, 29)
    }
];