namespace GameStore.Api.Models;

// Note: expect Id to match customer Id, as each customer can only have one basket
public class CustomerBasket
{
    public Guid Id { get; set; }
    public List<BasketItem> Items { get; set; } = [];
}
