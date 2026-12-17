using MediatR;
using MicroService.Shared.Extension;

namespace Discount.API.Features.Discounts.GetByCode;

public static class GetByCodeDiscountEndpoint
{
    public static RouteGroupBuilder GetByCodeDiscountGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/{code}", async (string code, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetByCodeDiscountQuery(code));
            return result.ToResult();
        });

        return builder;
    }
}
