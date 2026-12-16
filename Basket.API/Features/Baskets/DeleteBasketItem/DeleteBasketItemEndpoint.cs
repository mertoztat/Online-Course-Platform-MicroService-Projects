using MediatR;
using MicroService.Shared.Extension;

namespace Basket.API.Features.Baskets.DeleteBasketItem;

public static class DeleteBasketItemEndpoint
{
    public static RouteGroupBuilder DeleteBasketItemGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/items/{courseId:guid}", async (Guid courseId, IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteBasketItemCommand(courseId));
            return result.ToResult();
        });

        return builder;
    }
}
