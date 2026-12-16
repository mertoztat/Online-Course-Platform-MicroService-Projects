using System.Net;
using System.Text.Json;
using Basket.API.Constants;
using MediatR;
using MicroService.Shared;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public class ApplyCouponCommandHandler(IDistributedCache distributedCache)
    : IRequestHandler<ApplyCouponCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(ApplyCouponCommand request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

        var basketAsJson = await distributedCache.GetStringAsync(cacheKey, cancellationToken);

        // a coupon can't be applied to a basket that doesn't exist
        if (string.IsNullOrEmpty(basketAsJson))
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        var basket = JsonSerializer.Deserialize<BasketData>(basketAsJson) ?? new BasketData();

        // coupon codes are case insensitive: "yilbasi20" and "YILBASI20" are the same coupon.
        // If the basket already has a coupon, the new one replaces it.
        basket.ApplyNewDiscount(request.Coupon.Trim().ToUpperInvariant(), request.DiscountRate);

        await distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(basket), cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
