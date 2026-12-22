using Order.Domain.Enums;

namespace Order.Domain.Tests.Enums;

// the numbers of the statuses are saved in the database: these tests make a change of them visible
public class OrderStatusTests
{
    [Theory]
    [InlineData(OrderStatus.WaitingForPayment, 1)]
    [InlineData(OrderStatus.Paid, 2)]
    [InlineData(OrderStatus.Cancelled, 3)]
    public void Status_keeps_its_number(OrderStatus status, int number)
    {
        Assert.Equal(number, (int)status);
    }

    [Fact]
    public void Zero_is_not_a_status()
    {
        // an order that was never initialised (status 0) must not look like a real one
        Assert.False(Enum.IsDefined(default(OrderStatus)));
    }
}
