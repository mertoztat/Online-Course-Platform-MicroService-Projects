using MicroService.Shared;

namespace Basket.API.Features.Baskets.AddBasketItem;

public record AddBasketCommand(Guid CourseId, string CourseName, decimal CoursePrice, string ImageUrl) : IRequestByServiceResult;
