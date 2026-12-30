using MicroService.Bus.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Order.Application.Contracts.Payments;
using Order.Application.Features.Orders.ConfirmPendingPayments;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Application.Tests.Features.Orders;

public class ConfirmPendingPaymentsCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 15, 10, 30, 0, TimeSpan.Zero);
    private static readonly Guid BuyerId = Guid.NewGuid();

    private readonly FakeOrderRepository _orders = new();
    private readonly FakePaymentService _payment = new();
    private readonly FakePublishEndpoint _bus = new();

    private PurchaseOrder AddWaitingOrder(TimeSpan age)
    {
        var order = PurchaseOrder.CreateUnPaid(Guid.NewGuid(), "1234567890", BuyerId,
            new Address("Line", "District", "City", "1"), (Now - age).UtcDateTime);
        order.AddItem(Guid.NewGuid(), "C# Course", 100m);
        order.ApplyDiscount(new Percentage(20m), "SUMMER20");
        _orders.Added.Add(order);

        return order;
    }

    private async Task<bool> Run()
    {
        var handler = new ConfirmPendingPaymentsCommandHandler(new FakeOrderQueries(_orders), _orders, _payment,
            new FakeUnitOfWork(_orders), _bus, new FixedTimeProvider(Now),
            NullLogger<ConfirmPendingPaymentsCommandHandler>.Instance);

        var result = await handler.Handle(new ConfirmPendingPaymentsCommand(), CancellationToken.None);

        return result.Data!.RunAgain;
    }

    [Fact]
    public async Task Stops_when_no_order_is_waiting()
    {
        Assert.False(await Run());
        Assert.Empty(_bus.Published);
    }

    [Fact]
    public async Task Marks_the_order_as_paid_and_publishes_it_when_the_payment_was_taken()
    {
        var order = AddWaitingOrder(TimeSpan.FromMinutes(2));
        var paymentId = Guid.NewGuid();
        _payment.Payments[order.Id] = new PaymentInfo(paymentId, BuyerId, 80m);

        var runAgain = await Run();

        Assert.False(runAgain);
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(paymentId, order.PaymentId);
        Assert.Equal(new OrderCreatedEvent(order.Id, BuyerId, "SUMMER20"), Assert.Single(_bus.Published));
    }

    [Fact]
    public async Task Stops_when_the_waiting_orders_have_no_payment()
    {
        var order = AddWaitingOrder(TimeSpan.FromMinutes(2));

        var runAgain = await Run();

        Assert.False(runAgain);
        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
        Assert.Empty(_bus.Published);
    }

    [Fact]
    public async Task Leaves_a_new_order_for_the_next_run()
    {
        var order = AddWaitingOrder(TimeSpan.FromSeconds(10));
        _payment.Payments[order.Id] = new PaymentInfo(Guid.NewGuid(), BuyerId, 80m);

        var runAgain = await Run();

        Assert.True(runAgain);
        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
    }

    [Fact]
    public async Task Runs_again_when_the_payment_service_cannot_be_reached()
    {
        AddWaitingOrder(TimeSpan.FromMinutes(2));
        _payment.Fails = true;

        Assert.True(await Run());
    }

    [Fact]
    public async Task Does_not_mark_an_order_when_the_amount_is_different()
    {
        var order = AddWaitingOrder(TimeSpan.FromMinutes(2));
        _payment.Payments[order.Id] = new PaymentInfo(Guid.NewGuid(), BuyerId, 1m);

        await Run();

        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
        Assert.Empty(_bus.Published);
    }
}
