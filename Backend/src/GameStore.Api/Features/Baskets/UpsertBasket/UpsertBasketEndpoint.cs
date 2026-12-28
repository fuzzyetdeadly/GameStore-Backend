using GameStore.Api.Data;
using GameStore.Api.Models;
using GameStore.Api.Shared.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Features.Baskets.UpsertBasket;

// Reminder: extension classes and methods should be static
public static class UpsertBasketEndpoint
{
    public static void MapUpsertBasket(this IEndpointRouteBuilder app)
    {
        // PUT /{user-guid}
        // Expect id to be id of user logged in to system
        // Will replace existing contents of basket
        app.MapPut("/{userId}", 
        async (
            Guid userId,
            UpsertBasketDto upsertBasketDto,
            GameStoreContext dbContext
        ) =>
        {
            // Check if basket exists
            // Do it async to avoid blocking the current thread
            var basket = await dbContext.CustomerBaskets
                .Include(basket => basket.Items)
                .FirstOrDefaultAsync(basket => basket.Id == userId);

            // If basket doesn't exist, create it
            if (basket is null)
            {
                basket = new CustomerBasket()
                {
                    Id = userId
                };

                dbContext.CustomerBaskets.Add(basket);
            }

            // Then populate the basket
            basket.Items = [.. upsertBasketDto.Items.Select(item => new BasketItem()
            {
                GameId = item.Id,
                Quantity = item.Quantity
            })];

            await dbContext.SaveChangesAsync();

            // Return 204 no content success
            return Results.NoContent();
        })
        .RequireAuthorization(Policies.UserAccess);
    }
}
