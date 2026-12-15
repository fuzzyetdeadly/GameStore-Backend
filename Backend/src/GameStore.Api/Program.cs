using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;
using GameStore.Api.Shared.Timing;

var builder = WebApplication.CreateBuilder(args);

// Temp hard-coded
var connString = builder.Configuration.GetConnectionString("GameStore");

// DbContext is added as scoped
builder.Services.AddSqlite<GameStoreContext>(connString);

builder.Services.AddValidation();

var app = builder.Build();

// Endpoints
app.MapGames();
app.MapGenres();

// Middleware (order don't matter for this one)
app.UseMiddleware<RequestTimingMiddleware>();

// Handle database migrations/seeding
await app.InitializeDbAsync();

app.Run();
