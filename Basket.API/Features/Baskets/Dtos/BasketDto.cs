namespace Basket.API.Features.Baskets.Dtos;

public record BasketDto(
    List<BasketItemDto> Items,
    string? Coupon,
    decimal? DiscountRate,
    bool IsApplyDiscount,
    decimal TotalPrice,
    decimal TotalPriceWithAppliedDiscount);
