using MediatR;
using MicroService.Shared.Extension;
using MicroService.Shared.Identity;
using Order.Application.Features.Orders.GetAll;

namespace Order.API.Endpoints.Orders;

public static class GetAllOrdersEndpoint
{
    public static RouteGroupBuilder GetAllOrdersGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/", async (ICurrentUser currentUser, IMediator mediator, int page = 1, int pageSize = 20) =>
        {
            var result = await mediator.Send(new GetAllOrdersQuery(currentUser.UserId, page, pageSize));
            return result.ToResult();
        });

        return builder;
    }
}
