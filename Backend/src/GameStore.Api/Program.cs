using System.Diagnostics;
using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;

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
app.Use(async (context, next) =>
{
    var stopwatch = new Stopwatch();

    try
    {
        stopwatch.Start();

        await next();
    }
    finally
    {
        stopwatch.Stop();

        var elapsedMs = stopwatch.ElapsedMilliseconds;

        app.Logger.LogInformation(
            "{RequestMethod} {RequestPath} completed with status {StatusCode} in {ElapsedTime}ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs
        );
    }
});

// Handle database migrations/seeding
await app.InitializeDbAsync();

app.Run();
