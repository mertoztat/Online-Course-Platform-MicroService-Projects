namespace Basket.API.Features.Baskets.Dtos;

public record BasketItemDto(
    Guid CourseId,
    string CourseName,
    decimal CoursePrice,
    string? ImageUrl,
    decimal? PriceByApplyDiscountRate);
