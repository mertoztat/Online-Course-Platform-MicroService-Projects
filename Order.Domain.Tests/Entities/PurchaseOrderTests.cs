using System.Reflection;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;
using static Order.Domain.Tests.TestOrders;

namespace Order.Domain.Tests.Entities;

public class PurchaseOrderTests
{
    public class Creating
    {
        [Fact]
        public void New_order_is_waiting_for_the_payment_and_empty()
        {
            var id = Guid.NewGuid();
            var buyerId = Guid.NewGuid();
            var address = ValidAddress();

            var order = PurchaseOrder.CreateUnPaid(id, "1234567890", buyerId, address, CreatedUtc);

            Assert.Equal(id, order.Id);
            Assert.Equal("1234567890", order.Code);
            Assert.Equal(buyerId, order.BuyerId);
            Assert.Equal(address, order.Address);
            Assert.Equal(CreatedUtc, order.Created);
            Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
            Assert.Empty(order.Items);
            Assert.Equal(0m, order.TotalPrice);
            Assert.Equal(0m, order.TotalPriceWithAppliedDiscount);
            Assert.Null(order.DiscountRate);
            Assert.Null(order.PaymentId);
        }

        [Fact]
        public void Empty_order_id_is_refused()
        {
            var exception = Assert.Throws<DomainException>(() =>
                PurchaseOrder.CreateUnPaid(Guid.Empty, "1234567890", Guid.NewGuid(), ValidAddress(), CreatedUtc));

            Assert.Equal("The order id is required", exception.Message);
        }

        [Fact]
        public void Empty_buyer_id_is_refused()
        {
            var exception = Assert.Throws<DomainException>(() =>
                PurchaseOrder.CreateUnPaid(Guid.NewGuid(), "1234567890", Guid.Empty, ValidAddress(), CreatedUtc));

            Assert.Equal("The buyer id is required", exception.Message);
        }

        [Fact]
        public void Missing_address_is_refused()
        {
            var exception = Assert.Throws<DomainException>(() =>
                PurchaseOrder.CreateUnPaid(Guid.NewGuid(), "1234567890", Guid.NewGuid(), null!, CreatedUtc));

            Assert.Equal("The address is required", exception.Message);
        }

        [Fact]
        public void Empty_code_is_refused()
        {
            foreach (var empty in new string?[] { null, "", "   " })
            {
                var exception = Assert.Throws<DomainException>(() => NewOrder(empty!));

                Assert.Equal("The order code is required", exception.Message);
            }
        }

        [Fact]
        public void Code_is_trimmed()
        {
            Assert.Equal("1234567890", NewOrder("  1234567890  ").Code);
        }

        [Fact]
        public void Code_with_the_maximum_length_is_accepted()
        {
            var code = new string('1', PurchaseOrder.CodeMaxLength);

            Assert.Equal(code, NewOrder(code).Code);
        }

        [Fact]
        public void Code_longer_than_the_maximum_is_refused()
        {
            var exception = Assert.Throws<DomainException>(() => NewOrder(new string('1', PurchaseOrder.CodeMaxLength + 1)));

            Assert.Equal($"The order code can't be longer than {PurchaseOrder.CodeMaxLength} characters", exception.Message);
        }

        [Fact]
        public void Creation_time_has_to_be_in_utc()
        {
            // local and unspecified times are both refused, PostgreSQL only accepts UTC
            foreach (var kind in new[] { DateTimeKind.Local, DateTimeKind.Unspecified })
            {
                var time = DateTime.SpecifyKind(CreatedUtc, kind);

                var exception = Assert.Throws<DomainException>(() =>
                    PurchaseOrder.CreateUnPaid(Guid.NewGuid(), "1234567890", Guid.NewGuid(), ValidAddress(), time));

                Assert.Equal("The creation time must be in UTC", exception.Message);
            }
        }
    }

    public class Items
    {
        [Fact]
        public void Added_items_are_in_the_order()
        {
            var order = NewOrder();
            var first = Guid.NewGuid();
            var second = Guid.NewGuid();

            order.AddItem(first, "C# Course", 100m);
            order.AddItem(second, "Docker Course", 50m);

            Assert.Equal(new[] { first, second }, order.Items.Select(item => item.ProductId));
        }

        [Fact]
        public void The_same_product_can_not_be_added_twice()
        {
            var order = NewOrder();
            var productId = Guid.NewGuid();
            order.AddItem(productId, "C# Course", 100m);

            var exception = Assert.Throws<DomainException>(() => order.AddItem(productId, "C# Course", 100m));

            Assert.Equal("The product is already in the order", exception.Message);
            Assert.Single(order.Items);
        }

        [Fact]
        public void A_refused_item_leaves_the_order_as_it_was()
        {
            var order = OrderWithItem("100");

            Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), "Free Course", 0m));

            Assert.Single(order.Items);
            Assert.Equal(100m, order.TotalPrice);
            Assert.Equal(100m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void The_list_of_items_can_not_be_changed_from_outside()
        {
            var order = OrderWithItem();

            // the list itself is not reachable: it is a read only view, not the List the order uses
            Assert.False(order.Items is List<OrderItem>);

            var collection = (ICollection<OrderItem>)order.Items;
            Assert.True(collection.IsReadOnly);
            Assert.Throws<NotSupportedException>(() => collection.Add(order.Items.First()));
            Assert.Throws<NotSupportedException>(() => collection.Clear());
        }
    }

    public class Totals
    {
        [Fact]
        public void Without_a_discount_both_totals_are_the_sum_of_the_prices()
        {
            var order = NewOrder();

            order.AddItem(Guid.NewGuid(), "C# Course", 100m);
            order.AddItem(Guid.NewGuid(), "Docker Course", 50m);

            Assert.Equal(150m, order.TotalPrice);
            Assert.Equal(150m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_discount_changes_only_the_amount_to_pay()
        {
            var order = NewOrder();
            order.AddItem(Guid.NewGuid(), "C# Course", 100m);
            order.AddItem(Guid.NewGuid(), "Docker Course", 50m);

            order.ApplyDiscount(new Percentage(20m));

            Assert.Equal(new Percentage(20m), order.DiscountRate);
            Assert.Equal(150m, order.TotalPrice);
            Assert.Equal(120m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void An_item_added_after_the_discount_gets_the_discount_too()
        {
            var order = NewOrder();
            order.AddItem(Guid.NewGuid(), "C# Course", 100m);
            order.AddItem(Guid.NewGuid(), "Docker Course", 50m);
            order.ApplyDiscount(new Percentage(20m));

            order.AddItem(Guid.NewGuid(), "Go Course", 10.50m);

            Assert.Equal(160.50m, order.TotalPrice);
            Assert.Equal(128.40m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_new_discount_replaces_the_old_one()
        {
            var order = NewOrder();
            order.AddItem(Guid.NewGuid(), "C# Course", 100m);
            order.AddItem(Guid.NewGuid(), "Docker Course", 50m);
            order.AddItem(Guid.NewGuid(), "Go Course", 10.50m);
            order.ApplyDiscount(new Percentage(20m));

            order.ApplyDiscount(new Percentage(50m));

            // 50 + 25 + 5.25: calculated from the normal prices, not on top of the first discount
            Assert.Equal(new Percentage(50m), order.DiscountRate);
            Assert.Equal(160.50m, order.TotalPrice);
            Assert.Equal(80.25m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void Every_line_is_rounded_and_the_total_is_the_sum_of_the_rounded_lines()
        {
            var order = NewOrder();
            order.AddItem(Guid.NewGuid(), "A", 10.50m);   // 8.925 -> 8.93
            order.AddItem(Guid.NewGuid(), "B", 9.99m);    // 8.4915 -> 8.49

            order.ApplyDiscount(new Percentage(15m));

            Assert.Equal(20.49m, order.TotalPrice);
            Assert.Equal(17.42m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_discount_can_be_applied_to_an_order_without_items_and_counts_for_the_next_ones()
        {
            var order = NewOrder();

            order.ApplyDiscount(new Percentage(10m));
            order.AddItem(Guid.NewGuid(), "C# Course", 100m);

            Assert.Equal(100m, order.TotalPrice);
            Assert.Equal(90m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_hundred_percent_discount_is_rejected_and_changes_nothing()
        {
            var order = OrderWithItem("599.90");
            order.ApplyDiscount(new Percentage(20m));

            var exception = Assert.Throws<DomainException>(() => order.ApplyDiscount(new Percentage(100m)));

            Assert.Equal("The discount must be less than 100%", exception.Message);
            Assert.Equal(new Percentage(20m), order.DiscountRate);
            Assert.Equal(479.92m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_hundred_percent_discount_is_rejected_on_an_order_without_items_too()
        {
            var order = NewOrder();

            Assert.Throws<DomainException>(() => order.ApplyDiscount(new Percentage(100m)));

            Assert.Null(order.DiscountRate);
        }

        [Fact]
        public void The_biggest_discount_that_leaves_something_to_pay_is_accepted()
        {
            var order = OrderWithItem("100");

            order.ApplyDiscount(new Percentage(99.99m));

            Assert.Equal(0.01m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_discount_that_rounds_the_amount_to_zero_is_rejected_and_changes_nothing()
        {
            var order = OrderWithItem("1");

            // 1.00 * 0.40% = 0.004 -> 0.00
            var exception = Assert.Throws<DomainException>(() => order.ApplyDiscount(new Percentage(99.60m)));

            Assert.Equal("The amount to pay must be greater than 0", exception.Message);
            Assert.Null(order.DiscountRate);
            Assert.Equal(1m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void A_discount_whose_line_rounds_up_to_one_cent_is_accepted()
        {
            var order = OrderWithItem("1");

            // 1.00 * 0.50% = 0.005 -> 0.01 (half rounds away from zero)
            order.ApplyDiscount(new Percentage(99.50m));

            Assert.Equal(0.01m, order.TotalPriceWithAppliedDiscount);
        }

        [Fact]
        public void An_item_that_rounds_to_zero_as_the_only_line_is_rejected_and_not_added()
        {
            var order = NewOrder();
            order.ApplyDiscount(new Percentage(99.60m));

            var exception = Assert.Throws<DomainException>(() => order.AddItem(Guid.NewGuid(), "C# Course", 1m));

            Assert.Equal("The amount to pay must be greater than 0", exception.Message);
            Assert.Empty(order.Items);
            Assert.Equal(0m, order.TotalPrice);
        }

        [Fact]
        public void An_item_that_rounds_to_zero_is_accepted_when_the_order_still_has_something_to_pay()
        {
            var order = OrderWithItem("100");
            order.ApplyDiscount(new Percentage(99.60m));

            order.AddItem(Guid.NewGuid(), "C# Course", 1m);

            Assert.Equal(2, order.Items.Count);
            Assert.Equal(0.40m, order.TotalPriceWithAppliedDiscount);
        }
    }

    public class Encapsulation
    {
        [Theory]
        [InlineData(typeof(PurchaseOrder))]
        [InlineData(typeof(OrderItem))]
        public void Nothing_can_be_set_from_outside_and_nobody_can_create_the_object_directly(Type type)
        {
            var publicSetters = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.SetMethod is { IsPublic: true })
                .Select(property => property.Name);

            Assert.Empty(publicSetters);
            Assert.Empty(type.GetConstructors());
        }

        [Fact]
        public void The_order_is_only_created_through_its_factory_method()
        {
            var publicStaticMethods = typeof(PurchaseOrder)
                .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(method => method.Name);

            Assert.Equal(new[] { nameof(PurchaseOrder.CreateUnPaid) }, publicStaticMethods);
        }
    }
}
