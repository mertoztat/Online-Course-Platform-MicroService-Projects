using Basket.API.Features.Baskets.Dtos;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.GetBasket;

public record GetBasketQuery : IRequestByServiceResult<BasketDto>;
