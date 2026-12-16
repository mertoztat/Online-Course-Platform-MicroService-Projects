using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.RemoveCoupon;

public static class RemoveCouponEndpoint
{
    public static RouteGroupBuilder RemoveCouponGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/coupon", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new RemoveCouponCommand());
            return result.ToResult();
        });

        return builder;
    }
}
