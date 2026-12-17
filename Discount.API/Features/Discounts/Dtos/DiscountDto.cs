namespace Discount.API.Features.Discounts.Dtos;

public record DiscountDto(Guid Id, string Code, decimal Rate, DateTime Expired);
