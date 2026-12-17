using MediatR;
using MicroService.Shared.Extension;

namespace Discount.API.Features.Discounts.Create;

public static class CreateDiscountEndpoint
{
    public static RouteGroupBuilder CreateDiscountGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreateDiscountCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        });

        return builder;
    }
}
