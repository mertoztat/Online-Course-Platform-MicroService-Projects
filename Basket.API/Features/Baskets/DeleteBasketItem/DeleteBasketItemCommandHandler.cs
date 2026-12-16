using System.Net;
using System.Text.Json;
using Basket.API.Constants;
using MediatR;
using MicroService.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Features.Baskets.DeleteBasketItem;

public class DeleteBasketItemCommandHandler(IDistributedCache distributedCache)
    : IRequestHandler<DeleteBasketItemCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(DeleteBasketItemCommand request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

        var basketAsJson = await distributedCache.GetStringAsync(cacheKey, cancellationToken);

        if (string.IsNullOrEmpty(basketAsJson))
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        var basket = JsonSerializer.Deserialize<BasketData>(basketAsJson) ?? new BasketData();

        var basketItem = basket.Items.FirstOrDefault(x => x.CourseId == request.CourseId);

        if (basketItem is null)
        {
            return ServiceResult.Error("Basket item not found", HttpStatusCode.NotFound,
                $"The course with id {request.CourseId} is not in the basket");
        }

        basket.Items.Remove(basketItem);

        // an empty basket is not kept in redis
        if (basket.Items.Count == 0)
        {
            await distributedCache.RemoveAsync(cacheKey, cancellationToken);
        }
        else
        {
            await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(basket), cancellationToken);
        }

        return ServiceResult.SuccessAsNoContent();
    }
}
