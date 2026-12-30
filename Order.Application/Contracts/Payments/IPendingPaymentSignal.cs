namespace Order.Application.Contracts.Payments;

public interface IPendingPaymentSignal
{
    void Notify();

    Task WaitAsync(CancellationToken cancellationToken);
}
