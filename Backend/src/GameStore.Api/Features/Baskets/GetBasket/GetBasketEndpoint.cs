using GameStore.Api.Data;
using GameStore.Api.Models;
using GameStore.Api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Features.Baskets.GetBasket;

public static class GetBasketEndpoint
{
    public static void MapGetBasket(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{userId}", 
        async (
            Guid userId,
            GameStoreContext dbContext
        ) => 
        {
            // Validate userId
            if(userId == Guid.Empty)
            {
                return Results.BadRequest();
            }

            // Get basket including composite relations to item and games
            // Expected coursework to use `AsNoTracking`, but it didn't 
            // Unsure if there is a reason so left as it is.
            var basket = await dbContext.CustomerBaskets
                .Include(basket => basket.Items)
                .ThenInclude(item => item.Game)
                .FirstOrDefaultAsync(basket => basket.Id == userId)
                ?? new CustomerBasket()
                {
                    Id = userId
                };

            // Construct Dto, ordered by item name
            var dto = new GetBasketDto(
                userId,
                basket.Items.Select(item => new BasketItemDto(
                    item.GameId,
                    item.Game!.Name,
                    item.Game!.Price,
                    item.Quantity,
                    item.Game!.ImageUri
                )).OrderBy(item => item.Name)
            );

            // Return success
            return Results.Ok(dto);
        })
        .RequireAuthorization(Policies.UserAccess);
    }
}
