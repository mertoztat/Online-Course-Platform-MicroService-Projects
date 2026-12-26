using MicroService.Shared;

namespace Basket.API.Features.Baskets.AddBasketItem;

// only the id: the name, price and image are read from the catalog, the client can't choose them
public record AddBasketCommand(Guid CourseId) : IRequestByServiceResult;
