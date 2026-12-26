namespace GameStore.Api.Features.Baskets.GetBasket;

public record class BasketItemDto(
    Guid Id, 
    string Name,
    decimal Price,
    int Quantity,
    string ImageUri
);

public record class GetBasketDto(
    Guid CustomerId,
    IEnumerable<BasketItemDto> Items
)
{
    public decimal TotalAmount => Items.Sum(item => item.Price * item.Quantity);
}
