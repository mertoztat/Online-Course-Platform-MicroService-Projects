namespace Basket.API.Features.Baskets.AddBasketItem;

public record AddBasketCommand(Guid CourseId, string CourseName, decimal CoursePrice, string ImageUrl);
