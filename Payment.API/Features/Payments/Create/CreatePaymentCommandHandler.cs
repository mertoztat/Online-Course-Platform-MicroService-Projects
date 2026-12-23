using System.Net;
using MassTransit;
using MediatR;
using MicroService.Shared;
using Payment.API.Repositories;

namespace Payment.API.Features.Payments.Create;

public class CreatePaymentCommandHandler(IPaymentStore store, TimeProvider timeProvider)
    : IRequestHandler<CreatePaymentCommand, ServiceResult<CreatePaymentResponse>>
{
    public async Task<ServiceResult<CreatePaymentResponse>> Handle(CreatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var payment = new PaymentTransaction(NewId.NextSequentialGuid(), request.OrderId, request.OrderCode.Trim(),
            request.BuyerId, request.Amount, timeProvider.GetUtcNow());

        var (saved, created) = await store.AddIfNotExistsAsync(payment, cancellationToken);

        if (!created && (saved.Amount != request.Amount || saved.BuyerId != request.BuyerId))
        {
            return ServiceResult<CreatePaymentResponse>.Error("The order already has a payment", HttpStatusCode.Conflict,
                $"The order {saved.OrderId} was already paid with the amount {saved.Amount}");
        }

        var response = new CreatePaymentResponse(saved.Id);

        return created
            ? ServiceResult<CreatePaymentResponse>.SuccessAsCreated(response, $"/api/v1/payments/{saved.Id}")
            : ServiceResult<CreatePaymentResponse>.SuccessAsOk(response);
    }
}
