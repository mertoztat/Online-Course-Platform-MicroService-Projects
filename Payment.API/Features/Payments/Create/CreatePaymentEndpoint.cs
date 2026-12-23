using MediatR;
using MicroService.Shared.Extension;

namespace Payment.API.Features.Payments.Create;

public static class CreatePaymentEndpoint
{
    public static RouteGroupBuilder CreatePaymentGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreatePaymentCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        });

        return builder;
    }
}
