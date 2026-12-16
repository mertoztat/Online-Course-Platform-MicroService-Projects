using System.Text.Json;
using AutoMapper;
using Basket.API.Constants;
using Basket.API.Features.Baskets.Dtos;
using MediatR;
using MicroService.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Features.Baskets.GetBasket;

public class GetBasketQueryHandler(IDistributedCache distributedCache, IMapper mapper)
    : IRequestHandler<GetBasketQuery, ServiceResult<BasketDto>>
{
    public async Task<ServiceResult<BasketDto>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

        var basketAsJson = await distributedCache.GetStringAsync(cacheKey, cancellationToken);

        // a user without a basket simply has an empty basket
        var basket = string.IsNullOrEmpty(basketAsJson)
            ? new BasketData()
            : JsonSerializer.Deserialize<BasketData>(basketAsJson) ?? new BasketData();

        var basketDto = mapper.Map<BasketDto>(basket);

        return ServiceResult<BasketDto>.SuccessAsOk(basketDto);
    }
}
