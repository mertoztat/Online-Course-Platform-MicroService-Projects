using System.Linq.Expressions;
using MassTransit;
using Order.Application.Contracts;
using Order.Application.Contracts.Baskets;
using Order.Application.Contracts.Payments;
using Order.Application.Contracts.Persistence;
using Order.Application.Features.Orders.GetAll;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Application.Tests;

internal sealed class FakeBasketService : IBasketService
{
    public BasketSnapshot Basket { get; set; } = BasketSnapshot.Empty;

    public bool Unavailable { get; set; }

    public Guid? AskedBuyerId { get; private set; }

    public Task<BasketSnapshot> GetBasketAsync(Guid buyerId, CancellationToken cancellationToken)
    {
        AskedBuyerId = buyerId;

        return Unavailable
            ? throw new BasketUnavailableException("The basket service could not be reached")
            : Task.FromResult(Basket);
    }
}

internal sealed class FakePaymentService : IPaymentService
{
    public Guid PaymentId { get; } = Guid.NewGuid();

    public bool Fails { get; set; }

    public List<PaymentRequest> Requests { get; } = [];

    public Dictionary<Guid, PaymentInfo> Payments { get; } = [];

    public Task<PaymentInfo?> FindByOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return Fails
            ? throw new PaymentRequestFailedException("The payment service could not be reached")
            : Task.FromResult(Payments.GetValueOrDefault(orderId));
    }

    public Task<Guid> PayAsync(PaymentRequest request, CancellationToken cancellationToken)
    {
        Requests.Add(request);

        return Fails
            ? throw new PaymentRequestFailedException("The payment service could not be reached")
            : Task.FromResult(PaymentId);
    }
}

internal sealed class FakeOrderRepository : IGenericRepository<PurchaseOrder>
{
    public List<PurchaseOrder> Added { get; } = [];

    public HashSet<string> ExistingCodes { get; } = [];

    public int AnyCalls { get; private set; }

    public Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Added.FirstOrDefault(x => x.Id == id));
    }

    public Task AddAsync(PurchaseOrder entity, CancellationToken cancellationToken)
    {
        Added.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(PurchaseOrder entity)
    {
    }

    public void Remove(PurchaseOrder entity)
    {
        Added.Remove(entity);
    }

    // the predicate really runs, against orders that have the existing codes
    public Task<bool> AnyAsync(Expression<Func<PurchaseOrder, bool>> predicate, CancellationToken cancellationToken)
    {
        AnyCalls++;

        var existing = ExistingCodes.Select(code => PurchaseOrder.CreateUnPaid(Guid.NewGuid(), code, Guid.NewGuid(),
            new Address("Line", "District", "City", "1"), DateTime.UtcNow));

        return Task.FromResult(existing.Concat(Added).Any(predicate.Compile()));
    }
}

internal sealed class FakeUnitOfWork(FakeOrderRepository orders) : IUnitOfWork
{
    // the status of every added order at each save
    public List<OrderStatus[]> Saves { get; } = [];

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        Saves.Add(orders.Added.Select(x => x.Status).ToArray());
        return Task.FromResult(1);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task CommitTransactionAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task RollbackTransactionAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
}

internal sealed class FakePendingPaymentSignal : IPendingPaymentSignal
{
    public int Notifications { get; private set; }

    public void Notify() => Notifications++;

    public Task WaitAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

internal sealed class FakeOrderQueries(FakeOrderRepository orders) : IOrderQueries
{
    public Task<OrderListDto> GetByBuyerAsync(Guid buyerId, int page, int pageSize,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<WaitingOrder>> GetWaitingForPaymentAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<WaitingOrder>>(orders.Added
            .Where(x => x.Status == OrderStatus.WaitingForPayment)
            .Select(x => new WaitingOrder(x.Id, x.Created))
            .ToList());
    }
}

internal sealed class FakePublishEndpoint : IPublishEndpoint
{
    public List<object> Published { get; } = [];

    public Task Publish<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        Published.Add(message);
        return Task.CompletedTask;
    }

    public ConnectHandle ConnectPublishObserver(IPublishObserver observer) => throw new NotSupportedException();

    public Task Publish<T>(T message, IPipe<PublishContext<T>> publishPipe,
        CancellationToken cancellationToken = default) where T : class => throw new NotSupportedException();

    public Task Publish<T>(T message, IPipe<PublishContext> publishPipe,
        CancellationToken cancellationToken = default) where T : class => throw new NotSupportedException();

    public Task Publish(object message, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public Task Publish(object message, IPipe<PublishContext> publishPipe,
        CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task Publish(object message, Type messageType, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public Task Publish(object message, Type messageType, IPipe<PublishContext> publishPipe,
        CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task Publish<T>(object values, CancellationToken cancellationToken = default) where T : class =>
        throw new NotSupportedException();

    public Task Publish<T>(object values, IPipe<PublishContext<T>> publishPipe,
        CancellationToken cancellationToken = default) where T : class => throw new NotSupportedException();

    public Task Publish<T>(object values, IPipe<PublishContext> publishPipe,
        CancellationToken cancellationToken = default) where T : class => throw new NotSupportedException();
}

internal sealed class FixedIdGenerator(Guid id) : IIdGenerator
{
    public Guid New() => id;
}

internal sealed class QueueCodeGenerator(params string[] codes) : IOrderCodeGenerator
{
    private readonly Queue<string> _codes = new(codes);

    public string Generate() => _codes.Dequeue();
}

internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
