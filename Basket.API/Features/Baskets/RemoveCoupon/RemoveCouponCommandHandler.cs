using System.Net;
using Basket.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.RemoveCoupon;

public class RemoveCouponCommandHandler(IBasketStore basketStore)
    : IRequestHandler<RemoveCouponCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(RemoveCouponCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketStore.GetAsync(cancellationToken);

        if (basket is null)
        {
            return ServiceResult.Error("Basket not found", HttpStatusCode.NotFound,
                "The user doesn't have a basket");
        }

        if (!basket.IsApplyDiscount)
        {
            return ServiceResult.Error("Coupon not found", HttpStatusCode.NotFound,
                "There is no coupon applied to the basket");
        }

        basket.ClearDiscount();

        await basketStore.SaveAsync(basket, cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
