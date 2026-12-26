using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;
using Order.Application.Features.Orders.Create;

namespace Order.API.Endpoints.Orders;

public record CreateOrderRequest(AddressDto Address);

public static class CreateOrderEndpoint
{
    public static RouteGroupBuilder CreateOrderGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreateOrderRequest request, ICurrentUser currentUser, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateOrderCommand(currentUser.UserId, request.Address));
            return result.ToResult();
        });

        return builder;
    }
}
