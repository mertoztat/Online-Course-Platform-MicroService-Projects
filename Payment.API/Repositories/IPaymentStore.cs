using Payment.API.Features.Payments;

namespace Payment.API.Repositories;

public interface IPaymentStore
{
    Task<(PaymentTransaction Payment, bool Created)> AddIfNotExistsAsync(PaymentTransaction payment,
        CancellationToken cancellationToken);

    Task<PaymentTransaction?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
}
