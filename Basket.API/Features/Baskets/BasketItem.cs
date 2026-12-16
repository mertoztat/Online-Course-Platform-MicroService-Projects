namespace Basket.API.Features.Baskets;

public record BasketItem(
    Guid CourseId,
    string CourseName,
    decimal CoursePrice,
    string ImageUrl,
    decimal? PriceByApplyDiscountRate = null);
