using MediatR;
using MicroService.Shared.Extension;
using MicroService.Shared.Identity;
using Order.Application.Features.Orders.GetById;

namespace Order.API.Endpoints.Orders;

public static class GetOrderByIdEndpoint
{
    public static RouteGroupBuilder GetOrderByIdGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/{id:guid}", async (Guid id, ICurrentUser currentUser, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetOrderByIdQuery(id, currentUser.UserId));
            return result.ToResult();
        });

        return builder;
    }
}
