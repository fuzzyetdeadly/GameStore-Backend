using GameStore.Api.Data;
using GameStore.Api.Features.Baskets;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;
using GameStore.Api.Shared.Authorization;
using GameStore.Api.Shared.ErrorHandling;
using GameStore.Api.Shared.FileUpload;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

// Temp hard-coded
var connString = builder.Configuration.GetConnectionString("GameStore");

builder.Services.AddProblemDetails()
                .AddExceptionHandler<GlobalExceptionHandler>();

// DbContext is added as scoped
builder.Services.AddSqlite<GameStoreContext>(connString);

builder.Services.AddValidation();

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod | HttpLoggingFields.RequestPath | 
        HttpLoggingFields.ResponseStatusCode | HttpLoggingFields.Duration;
    options.CombineLogs = true;
});

builder.Services.AddOpenApi();

// Register file uploadi services
builder.Services.AddHttpContextAccessor()
                .AddSingleton<FileUploader>();

// Authentication
builder.Services.AddAuthentication()
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters.RoleClaimType = "role";
                });

// Authorization
// Allow users of our front-end to access everything
builder.AddGameStoreAuthorization();

var app = builder.Build();

// Serve static files from 'wwwroot'
app.UseStaticFiles();

// Explicitly declare authz middleware
// Otherwise, it is added by the authorization service, blocking static files
app.UseAuthorization();

// Endpoints
app.MapGames();
app.MapGenres();
app.MapBaskets();

// Middleware (order usually matters)
app.UseHttpLogging();

if(app.Environment.IsDevelopment())
{
    // Only map for development. Shouldn't expose API to prod
    app.MapOpenApi();
}
else
{
    // Handles exceptions and adds problem details for it
    app.UseExceptionHandler();
}

// Adds default problem details for bodyless responses
app.UseStatusCodePages();

// Handle database migrations/seeding
await app.InitializeDbAsync();

app.Run();
