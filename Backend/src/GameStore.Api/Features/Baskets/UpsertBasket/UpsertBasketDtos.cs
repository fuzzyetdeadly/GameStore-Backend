namespace GameStore.Api.Features.Baskets.UpsertBasket;

public record class UpsertBasketDto(List<UpsertBasketItemDto> Items);

public record class UpsertBasketItemDto(Guid Id, int Quantity);
