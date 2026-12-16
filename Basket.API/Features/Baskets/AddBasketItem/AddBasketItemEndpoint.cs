using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.AddBasketItem;

public static class AddBasketItemEndpoint
{
    public static RouteGroupBuilder AddBasketItemGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/items", async (AddBasketCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        });

        return builder;
    }
}
