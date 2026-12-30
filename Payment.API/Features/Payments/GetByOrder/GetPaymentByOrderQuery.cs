using System.Net;
using MediatR;
using MicroService.Shared;
using Payment.API.Repositories;

namespace Payment.API.Features.Payments.GetByOrder;

public record GetPaymentByOrderQuery(Guid OrderId) : IRequestByServiceResult<PaymentDto>;

public record PaymentDto(Guid Id, Guid OrderId, Guid BuyerId, decimal Amount);

public class GetPaymentByOrderQueryHandler(IPaymentStore store)
    : IRequestHandler<GetPaymentByOrderQuery, ServiceResult<PaymentDto>>
{
    public async Task<ServiceResult<PaymentDto>> Handle(GetPaymentByOrderQuery request,
        CancellationToken cancellationToken)
    {
        var payment = await store.GetByOrderIdAsync(request.OrderId, cancellationToken);

        if (payment is null)
        {
            return ServiceResult<PaymentDto>.Error("Payment not found", HttpStatusCode.NotFound,
                $"The order {request.OrderId} has no payment");
        }

        return ServiceResult<PaymentDto>.SuccessAsOk(
            new PaymentDto(payment.Id, payment.OrderId, payment.BuyerId, payment.Amount));
    }
}
