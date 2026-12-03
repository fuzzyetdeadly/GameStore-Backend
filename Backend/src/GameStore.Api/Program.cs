using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var app = builder.Build();

// Initialize data
GameStoreData data = new();

// Endpoints
app.MapGames(data);
app.MapGenres(data);

app.Run();
