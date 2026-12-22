using System.Globalization;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Domain.Tests;

// small helpers so every test shows only what it is about
internal static class TestOrders
{
    public static readonly DateTime CreatedUtc = new(2027, 1, 15, 10, 30, 0, DateTimeKind.Utc);

    // the values are written as text: an attribute can't hold a decimal, and a double only approximates numbers like 12.345
    public static decimal D(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    public static Address ValidAddress() => new("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710");

    public static PurchaseOrder NewOrder(string code = "1234567890") =>
        PurchaseOrder.CreateUnPaid(Guid.NewGuid(), code, Guid.NewGuid(), ValidAddress(), CreatedUtc);

    public static PurchaseOrder OrderWithItem(string price = "100")
    {
        var order = NewOrder();
        order.AddItem(Guid.NewGuid(), "C# Course", D(price));
        return order;
    }

    // an order in the wanted status; it always has one line so that it can be paid
    public static PurchaseOrder InStatus(OrderStatus status)
    {
        var order = OrderWithItem();

        if (status == OrderStatus.Paid)
        {
            order.MarkAsPaid(Guid.NewGuid());
        }

        if (status == OrderStatus.Cancelled)
        {
            order.Cancel();
        }

        return order;
    }
}
