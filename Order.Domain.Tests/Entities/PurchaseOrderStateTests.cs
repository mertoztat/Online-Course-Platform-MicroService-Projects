using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;
using static Order.Domain.Tests.TestOrders;

namespace Order.Domain.Tests.Entities;

// only an order that is waiting for the payment can be changed. Paid and cancelled orders are closed
public class PurchaseOrderStateTests
{
    private static void Do(string operation, PurchaseOrder order)
    {
        switch (operation)
        {
            case "AddItem": order.AddItem(Guid.NewGuid(), "Another Course", 20m); break;
            case "ApplyDiscount": order.ApplyDiscount(new Percentage(10m)); break;
            case "MarkAsPaid": order.MarkAsPaid(Guid.NewGuid()); break;
            case "Cancel": order.Cancel(); break;
            default: throw new ArgumentException(operation);
        }
    }

    [Theory]
    [InlineData("AddItem")]
    [InlineData("ApplyDiscount")]
    [InlineData("MarkAsPaid")]
    [InlineData("Cancel")]
    public void Every_change_is_allowed_while_the_order_waits_for_the_payment(string operation)
    {
        var order = InStatus(OrderStatus.WaitingForPayment);

        var exception = Record.Exception(() => Do(operation, order));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("AddItem", OrderStatus.Paid)]
    [InlineData("ApplyDiscount", OrderStatus.Paid)]
    [InlineData("MarkAsPaid", OrderStatus.Paid)]
    [InlineData("Cancel", OrderStatus.Paid)]
    [InlineData("AddItem", OrderStatus.Cancelled)]
    [InlineData("ApplyDiscount", OrderStatus.Cancelled)]
    [InlineData("MarkAsPaid", OrderStatus.Cancelled)]
    [InlineData("Cancel", OrderStatus.Cancelled)]
    public void Every_change_is_refused_after_the_order_is_paid_or_cancelled(string operation, OrderStatus status)
    {
        var order = InStatus(status);

        var exception = Assert.Throws<DomainException>(() => Do(operation, order));

        Assert.Equal($"The order can't be changed because its status is {status}", exception.Message);
    }

    [Theory]
    [InlineData("AddItem", OrderStatus.Paid)]
    [InlineData("ApplyDiscount", OrderStatus.Paid)]
    [InlineData("MarkAsPaid", OrderStatus.Paid)]
    [InlineData("Cancel", OrderStatus.Paid)]
    [InlineData("AddItem", OrderStatus.Cancelled)]
    [InlineData("ApplyDiscount", OrderStatus.Cancelled)]
    [InlineData("MarkAsPaid", OrderStatus.Cancelled)]
    [InlineData("Cancel", OrderStatus.Cancelled)]
    public void A_refused_change_leaves_a_closed_order_exactly_as_it_was(string operation, OrderStatus status)
    {
        var order = InStatus(status);
        var paymentId = order.PaymentId;
        var itemCount = order.Items.Count;
        var total = order.TotalPriceWithAppliedDiscount;
        var discount = order.DiscountRate;

        Assert.Throws<DomainException>(() => Do(operation, order));

        Assert.Equal(status, order.Status);
        Assert.Equal(paymentId, order.PaymentId);
        Assert.Equal(itemCount, order.Items.Count);
        Assert.Equal(total, order.TotalPriceWithAppliedDiscount);
        Assert.Equal(discount, order.DiscountRate);
    }

    [Fact]
    public void Paying_an_order_makes_it_paid_and_keeps_the_payment_id()
    {
        var order = OrderWithItem();
        var paymentId = Guid.NewGuid();

        order.MarkAsPaid(paymentId);

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(paymentId, order.PaymentId);
    }

    [Fact]
    public void An_order_without_a_line_can_not_be_paid()
    {
        var order = NewOrder();

        var exception = Assert.Throws<DomainException>(() => order.MarkAsPaid(Guid.NewGuid()));

        Assert.Equal("An order without a line can't be paid", exception.Message);
        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
        Assert.Null(order.PaymentId);
    }

    [Fact]
    public void The_payment_id_is_required()
    {
        var order = OrderWithItem();

        var exception = Assert.Throws<DomainException>(() => order.MarkAsPaid(Guid.Empty));

        Assert.Equal("The payment id is required", exception.Message);
        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
        Assert.Null(order.PaymentId);
    }

    [Fact]
    public void A_second_payment_does_not_replace_the_first_one()
    {
        var order = OrderWithItem();
        var firstPayment = Guid.NewGuid();
        order.MarkAsPaid(firstPayment);

        Assert.Throws<DomainException>(() => order.MarkAsPaid(Guid.NewGuid()));

        Assert.Equal(firstPayment, order.PaymentId);
    }

    [Fact]
    public void Cancelling_an_order_that_waits_for_the_payment_closes_it_without_a_payment()
    {
        var order = OrderWithItem();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Null(order.PaymentId);
    }

    [Fact]
    public void A_cancelled_order_can_not_be_paid_later()
    {
        // for example the payment succeeds after the order expired: the order must not become paid by itself
        var order = OrderWithItem();
        order.Cancel();

        Assert.Throws<DomainException>(() => order.MarkAsPaid(Guid.NewGuid()));

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Null(order.PaymentId);
    }

    [Fact]
    public void The_status_rule_is_checked_before_the_other_rules()
    {
        // a cancelled order without lines: the reason of the refusal is the status, not the missing line
        var order = NewOrder();
        order.Cancel();

        var exception = Assert.Throws<DomainException>(() => order.MarkAsPaid(Guid.NewGuid()));

        Assert.Equal("The order can't be changed because its status is Cancelled", exception.Message);
    }
}
