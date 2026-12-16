using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.GetBasket;

public static class GetBasketEndpoint
{
    public static RouteGroupBuilder GetBasketGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetBasketQuery());
            return result.ToResult();
        });

        return builder;
    }
}
