using MediatR;
using MicroService.Shared.Extension;

namespace Payment.API.Features.Payments.GetByOrder;

public static class GetPaymentByOrderEndpoint
{
    public static RouteGroupBuilder GetPaymentByOrderGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/by-order/{orderId:guid}", async (Guid orderId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetPaymentByOrderQuery(orderId));
            return result.ToResult();
        });

        return builder;
    }
}
