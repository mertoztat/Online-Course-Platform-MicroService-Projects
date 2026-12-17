using System.Net;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public class ApplyCouponCommandHandler(IBasketStore basketStore)
    : IRequestHandler<ApplyCouponCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(ApplyCouponCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketStore.GetAsync(cancellationToken);

        // a coupon can't be applied to a basket that doesn't exist
        if (basket is null)
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        // coupon codes are case insensitive: "yilbasi20" and "YILBASI20" are the same coupon.
        // If the basket already has a coupon, the new one replaces it.
        basket.ApplyNewDiscount(request.Coupon.Trim().ToUpperInvariant(), request.DiscountRate);

        await basketStore.SaveAsync(basket, cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
