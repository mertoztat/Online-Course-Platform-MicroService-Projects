using Order.Application.Contracts.Payments;
using Refit;

namespace Order.Infrastructure.Payments;

public interface IPaymentApi
{
    [Post("/api/v1/payments")]
    Task<IApiResponse<CreatePaymentResponse>> CreateAsync([Body] CreatePaymentRequest request,
        CancellationToken cancellationToken);

    [Get("/api/v1/payments/by-order/{orderId}")]
    Task<IApiResponse<PaymentResponse>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken);
}

public record PaymentResponse(PaymentInfo? Data);

public record CreatePaymentRequest(Guid OrderId, string OrderCode, Guid BuyerId, decimal Amount);

public record CreatePaymentResponse(CreatedPayment? Data);

public record CreatedPayment(Guid Id);
