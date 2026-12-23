using Refit;

namespace Order.Infrastructure.Payments;

public interface IPaymentApi
{
    [Post("/api/v1/payments")]
    Task<IApiResponse<CreatePaymentResponse>> CreateAsync([Body] CreatePaymentRequest request,
        CancellationToken cancellationToken);
}

public record CreatePaymentRequest(Guid OrderId, string OrderCode, Guid BuyerId, decimal Amount);

public record CreatePaymentResponse(CreatedPayment? Data);

public record CreatedPayment(Guid Id);
