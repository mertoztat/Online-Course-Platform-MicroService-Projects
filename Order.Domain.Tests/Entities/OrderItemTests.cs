using System.Reflection;
using Order.Domain.Entities;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;
using static Order.Domain.Tests.TestOrders;

namespace Order.Domain.Tests.Entities;

// an order line can only be created by the order (OrderItem.Create is internal),
// so the lines are tested the way they are really used: through PurchaseOrder.AddItem
public class OrderItemTests
{
    private static OrderItem AddedItem(string name, string price)
    {
        var order = NewOrder();
        order.AddItem(Guid.NewGuid(), name, D(price));
        return order.Items.Single();
    }

    [Fact]
    public void Valid_item_keeps_the_product_name_and_price_of_that_moment()
    {
        var productId = Guid.NewGuid();
        var order = NewOrder();

        order.AddItem(productId, "C# Course", 10.50m);

        var item = order.Items.Single();
        Assert.Equal(productId, item.ProductId);
        Assert.Equal("C# Course", item.ProductName);
        Assert.Equal(10.50m, item.UnitPrice);
    }

    [Fact]
    public void Product_name_is_trimmed()
    {
        Assert.Equal("C# Course", AddedItem("  C# Course  ", "10").ProductName);
    }

    [Fact]
    public void Empty_product_id_is_refused()
    {
        var order = NewOrder();

        var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.Empty, "C# Course", 10m));

        Assert.Equal("The product id is required", exception.Message);
    }

    [Fact]
    public void Empty_product_name_is_refused()
    {
        var order = NewOrder();

        foreach (var empty in new string?[] { null, "", "   " })
        {
            var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), empty!, 10m));

            Assert.Equal("The product name is required", exception.Message);
        }
    }

    [Fact]
    public void Product_name_with_the_maximum_length_is_accepted()
    {
        var name = new string('a', OrderItem.ProductNameMaxLength);

        Assert.Equal(name, AddedItem(name, "10").ProductName);
    }

    [Fact]
    public void Product_name_longer_than_the_maximum_is_refused()
    {
        var order = NewOrder();
        var name = new string('a', OrderItem.ProductNameMaxLength + 1);

        var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), name, 10m));

        Assert.Equal($"The product name can't be longer than {OrderItem.ProductNameMaxLength} characters", exception.Message);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("-0.01")]
    public void Price_that_is_not_greater_than_zero_is_refused(string price)
    {
        var order = NewOrder();

        var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), "C# Course", D(price)));

        Assert.Equal("The unit price must be greater than 0", exception.Message);
    }

    [Theory]
    [InlineData("10.999")]
    [InlineData("0.001")]
    public void Price_with_more_than_two_decimals_is_refused(string price)
    {
        var order = NewOrder();

        var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), "C# Course", D(price)));

        Assert.Equal("The unit price can have at most 2 decimal places", exception.Message);
    }

    [Fact]
    public void The_smallest_price_is_one_cent()
    {
        Assert.Equal(0.01m, AddedItem("C# Course", "0.01").UnitPrice);
    }

    [Fact]
    public void Item_can_only_be_created_by_the_order()
    {
        var publicConstructors = typeof(OrderItem).GetConstructors();
        var publicCreate = typeof(OrderItem).GetMethod("Create", BindingFlags.Public | BindingFlags.Static);

        Assert.Empty(publicConstructors);
        Assert.Null(publicCreate);
    }

    // the rounding rule is the one of the basket: every line is rounded to 2 decimals, half a cent goes up
    [Theory]
    [InlineData("10.50", "20", "8.40")]
    [InlineData("9.99", "15", "8.49")]     // 8.4915
    [InlineData("10.50", "15", "8.93")]    // 8.925: exactly half a cent, goes up (banker's rounding would give 8.92)
    [InlineData("0.05", "50", "0.03")]     // 0.025: exactly half a cent, goes up
    [InlineData("599.90", "100", "0.00")]
    [InlineData("100", "0", "100.00")]
    [InlineData("100", "33.33", "66.67")]
    public void Discounted_price_is_rounded_to_two_decimals_and_half_a_cent_goes_up(string price, string rate, string expected)
    {
        var item = AddedItem("C# Course", price);

        Assert.Equal(D(expected), item.DiscountedPrice(new Percentage(D(rate))));
    }

    [Fact]
    public void Without_a_discount_the_price_stays_the_same()
    {
        Assert.Equal(10.50m, AddedItem("C# Course", "10.50").DiscountedPrice(null));
    }
}
