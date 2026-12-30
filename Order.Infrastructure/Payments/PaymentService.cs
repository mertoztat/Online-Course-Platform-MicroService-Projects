using System.Net;
using Order.Application.Contracts.Payments;
using Refit;

namespace Order.Infrastructure.Payments;

public class PaymentService(IPaymentApi paymentApi) : IPaymentService
{
    public async Task<PaymentInfo?> FindByOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        IApiResponse<PaymentResponse> response;

        try
        {
            response = await paymentApi.GetByOrderAsync(orderId, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested &&
                                          exception is HttpRequestException or TaskCanceledException)
        {
            throw new PaymentRequestFailedException(
                $"The payment service could not be reached for the order {orderId}", exception);
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode || response.Content?.Data is not { } payment)
            {
                throw new PaymentRequestFailedException(
                    $"The payment service didn't answer the payment of the order {orderId}: {(int)response.StatusCode}",
                    response.Error);
            }

            return payment;
        }
    }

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
