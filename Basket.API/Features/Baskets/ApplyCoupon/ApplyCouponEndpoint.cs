using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.ApplyCoupon;

public static class ApplyCouponEndpoint
{
    public static RouteGroupBuilder ApplyCouponGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/coupon", async (ApplyCouponCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        });

        return builder;
    }
}
