namespace Basket.API.Features.Baskets.Dtos;

public record BasketDto(List<BasketItemDto> Items, decimal TotalPrice);
