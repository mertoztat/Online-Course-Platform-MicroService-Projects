using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.DeleteBasket;

public static class DeleteBasketEndpoint
{
    public static RouteGroupBuilder DeleteBasketGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteBasketCommand());
            return result.ToResult();
        });

        return builder;
    }
}
