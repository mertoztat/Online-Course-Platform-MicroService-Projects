namespace Order.Application.Contracts.Payments;

public interface IPaymentService
{
    Task RequestPaymentAsync(PaymentRequest request, CancellationToken cancellationToken);
}
