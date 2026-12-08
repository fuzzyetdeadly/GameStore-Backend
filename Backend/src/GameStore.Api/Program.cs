using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;

var builder = WebApplication.CreateBuilder(args);

// Temp hard-coded
var connString = builder.Configuration.GetConnectionString("GameStore");

// DbContext is added as scoped
builder.Services.AddSqlite<GameStoreContext>(connString);

builder.Services.AddTransient<GameDataLogger>();
builder.Services.AddSingleton<GameStoreData>();

builder.Services.AddValidation();

var app = builder.Build();

// Endpoints
app.MapGames();
app.MapGenres();

// Handle database migrations/seeding
app.InitializeDb();

app.Run();
