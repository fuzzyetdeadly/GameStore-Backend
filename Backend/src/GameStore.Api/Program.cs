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
