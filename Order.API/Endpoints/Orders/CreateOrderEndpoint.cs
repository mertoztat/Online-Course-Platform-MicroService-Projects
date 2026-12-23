using MediatR;
using MicroService.Shared.Extension;
using Order.Application.Features.Orders.Create;

namespace Order.API.Endpoints.Orders;

public record CreateOrderRequest(AddressDto Address);

public static class CreateOrderEndpoint
{
    // the same test user as the basket service, until the buyer comes from the Keycloak token
    private static readonly Guid TestBuyerId = new("11111111-1111-1111-1111-111111111111");

    public static RouteGroupBuilder CreateOrderGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreateOrderRequest request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateOrderCommand(TestBuyerId, request.Address));
            return result.ToResult();
        });

        return builder;
    }
}
