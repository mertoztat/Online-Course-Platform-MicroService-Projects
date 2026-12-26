using System.Net;
using Basket.API.Repositories;
using Basket.API.Services;
using MediatR;
using MicroService.Shared;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public class ApplyCouponCommandHandler(IBasketStore basketStore, IDiscountApi discountApi)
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

        DiscountBody discount;

        try
        {
            using var response = await discountApi.GetByCodeAsync(request.Coupon.Trim(), cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ServiceResult.Error("Discount code not found", HttpStatusCode.NotFound,
                    $"The discount code {request.Coupon} was not found");
            }

            // the discount service answers 400 for an expired (or too long) code
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return ServiceResult.Error("Discount code can't be used", HttpStatusCode.BadRequest,
                    $"The discount code {request.Coupon} is expired or not valid");
            }

            if (!response.IsSuccessStatusCode || response.Content?.Data is not { } data)
            {
                return DiscountUnavailable();
            }

            discount = data;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
                                          exception is HttpRequestException or TaskCanceledException)
        {
            return DiscountUnavailable();
        }

        // If the basket already has a coupon, the new one replaces it.
        basket.ApplyNewDiscount(discount.Code, discount.Rate);

        await basketStore.SaveAsync(basket, cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }

    private static ServiceResult DiscountUnavailable()
    {
        return ServiceResult.Error("Discount service unavailable", HttpStatusCode.ServiceUnavailable,
            "The discount code couldn't be checked, try again later");
    }
}
