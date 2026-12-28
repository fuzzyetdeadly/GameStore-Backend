using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GameStore.Api.Data;
using GameStore.Api.Features.Games.Constants;
using GameStore.Api.Shared.Authorization;
using GameStore.Api.Shared.FileUpload;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Features.Games.UpdateGame;

public static class UpdateGameEndpoint
{
    public static void MapUpdateGame(this IEndpointRouteBuilder app)
    {
        // PUT /games/{id}
        app.MapPut("/{id}", async (
            Guid id, 
            [FromForm] UpdateGameDto gameDto, 
            GameStoreContext dbContext,
            FileUploader fileUploader,
            ClaimsPrincipal user) =>
        {
            // Attempt to determine userId
            // No auth check here as diff approach to be used later in course
            var currentUserId = user?.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if(string.IsNullOrEmpty(currentUserId))
            {
                return Results.Unauthorized();
            }

            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            // Attempt to handle file if any was provided (it's optional)
            if(gameDto.ImageFile is not null)
            {
                var result = await fileUploader.UploadFileAsync(
                    gameDto.ImageFile, 
                    StorageNames.GameImagesFolder);

                // If failed, return bad request with anonymous message object
                // Else, update imageUri
                if(!result.IsSuccess)
                {
                    return Results.BadRequest(new {message = result.ErrorMessage});
                }

                existingGame.ImageUri = result.FileUrl!;
            }

            // Note: this isn't concurrency safe.
            // For production ready code, should use a DB with concurrency control (for later)
            existingGame.Name = gameDto.Name;
            existingGame.GenreId = gameDto.GenreId;
            existingGame.Price = gameDto.Price;
            existingGame.ReleaseDate = gameDto.ReleaseDate;
            existingGame.Description = gameDto.Description;
            existingGame.LastUpdatedBy = currentUserId;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        })
        // We will use an auth header with JWT tokens, not cookies
        // Therfore, AF is not a concern for this project
        .DisableAntiforgery()
        .RequireAuthorization(Policies.AdminAccess);
    }
}
