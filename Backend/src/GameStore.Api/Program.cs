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

// Auto-migrate Db on startup
// Note: not recommended for prod, where multiple app instances may be started
// Better to have dedicated app to handle migrations, then have apps assume 
// Db is up to date.
app.MigrateDb();

app.Run();
