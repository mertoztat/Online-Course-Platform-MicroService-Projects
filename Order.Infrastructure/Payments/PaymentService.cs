using Order.Application.Contracts.Payments;
using Refit;

namespace Order.Infrastructure.Payments;

public class PaymentService(IPaymentApi paymentApi) : IPaymentService
{
    public async Task<Guid> PayAsync(PaymentRequest request, CancellationToken cancellationToken)
    {
        IApiResponse<CreatePaymentResponse> response;

        try
        {
            response = await paymentApi.CreateAsync(
                new CreatePaymentRequest(request.OrderId, request.OrderCode, request.BuyerId, request.Amount),
                cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
                                          exception is HttpRequestException or TaskCanceledException)
        {
            throw new PaymentRequestFailedException(
                $"The payment service could not be reached for the order {request.OrderId}", exception);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new PaymentRequestFailedException(
                    $"The payment service refused the payment of the order {request.OrderId}: {(int)response.StatusCode}",
                    response.Error);
            }

            return response.Content?.Data?.Id is { } paymentId && paymentId != Guid.Empty
                ? paymentId
                : throw new PaymentRequestFailedException(
                    $"The payment service answered without a payment id for the order {request.OrderId}");
        }
    }
}
