using System.Net;
using System.Text.Json;
using Basket.API.Constants;
using MediatR;
using MicroService.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Features.Baskets.RemoveCoupon;

public class RemoveCouponCommandHandler(IDistributedCache distributedCache)
    : IRequestHandler<RemoveCouponCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(RemoveCouponCommand request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

        var basketAsJson = await distributedCache.GetStringAsync(cacheKey, cancellationToken);

        if (string.IsNullOrEmpty(basketAsJson))
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        var basket = JsonSerializer.Deserialize<BasketData>(basketAsJson) ?? new BasketData();

        if (!basket.IsApplyDiscount)
        {
            return ServiceResult.Error("Coupon not found", HttpStatusCode.NotFound,
                "There is no coupon applied to the basket");
        }

        basket.ClearDiscount();

        await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(basket), cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
