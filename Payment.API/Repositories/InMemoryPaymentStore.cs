using System.Collections.Concurrent;
using Payment.API.Features.Payments;

namespace Payment.API.Repositories;

public class InMemoryPaymentStore : IPaymentStore
{
    private readonly ConcurrentDictionary<Guid, PaymentTransaction> _paymentsByOrderId = new();

    public Task<(PaymentTransaction Payment, bool Created)> AddIfNotExistsAsync(PaymentTransaction payment,
        CancellationToken cancellationToken)
    {
        var saved = _paymentsByOrderId.GetOrAdd(payment.OrderId, payment);

        return Task.FromResult((saved, ReferenceEquals(saved, payment)));
    }

    public Task<PaymentTransaction?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return Task.FromResult(_paymentsByOrderId.GetValueOrDefault(orderId));
    }
}
