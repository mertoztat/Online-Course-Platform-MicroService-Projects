using MicroService.Shared;

namespace Basket.API.Features.Baskets.DeleteBasketItem;

public record DeleteBasketItemCommand(Guid CourseId) : IRequestByServiceResult;
