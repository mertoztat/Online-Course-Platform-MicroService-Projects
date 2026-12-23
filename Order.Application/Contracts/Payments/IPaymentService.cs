namespace Order.Application.Contracts.Payments;

public interface IPaymentService
{
    Task<Guid> PayAsync(PaymentRequest request, CancellationToken cancellationToken);
}
