using System.Net;
using Order.Application.Features.Orders.Create;
using Order.Application.Features.Orders.GetById;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Application.Tests.Features.Orders;

public class GetOrderByIdQueryHandlerTests
{
    private static readonly Guid BuyerId = Guid.NewGuid();
    private static readonly DateTime Created = new(2027, 1, 15, 10, 30, 0, DateTimeKind.Utc);

    private readonly FakeOrderRepository _orders = new();

    private PurchaseOrder SavedOrder(decimal? discountRate = null)
    {
        var order = PurchaseOrder.CreateUnPaid(Guid.NewGuid(), "1234567890", BuyerId,
            new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710"), Created);
        order.AddItem(Guid.NewGuid(), "C# Course", 100m);
        order.AddItem(Guid.NewGuid(), "Docker Course", 50m);

        if (discountRate is { } rate)
        {
            order.ApplyDiscount(new Percentage(rate));
        }

        _orders.Added.Add(order);
        return order;
    }

    private Task<MicroService.Shared.ServiceResult<OrderDto>> Handle(Guid id, Guid buyerId) =>
        new GetOrderByIdQueryHandler(_orders).Handle(new GetOrderByIdQuery(id, buyerId), CancellationToken.None);

    [Fact]
    public async Task Returns_the_order_with_its_items_address_and_discounted_prices()
    {
        var order = SavedOrder(discountRate: 20m);
        var paymentId = Guid.NewGuid();
        order.MarkAsPaid(paymentId);

        var result = await Handle(order.Id, BuyerId);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        var dto = result.Data!;
        Assert.Equal((order.Id, "1234567890", "Paid", Created), (dto.Id, dto.Code, dto.Status, dto.Created));
        Assert.Equal(new AddressDto("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710"), dto.Address);
        Assert.Equal((20m, 150m, 120m), (dto.DiscountRate, dto.TotalPrice, dto.TotalPriceWithAppliedDiscount));
        Assert.Equal(paymentId, dto.PaymentId);
        Assert.Collection(dto.Items,
            x => Assert.Equal(("C# Course", 100m, 80m), (x.ProductName, x.UnitPrice, x.DiscountedPrice)),
            x => Assert.Equal(("Docker Course", 50m, 40m), (x.ProductName, x.UnitPrice, x.DiscountedPrice)));
    }

    [Fact]
    public async Task An_unpaid_order_without_a_coupon_has_no_payment_and_no_discount()
    {
        var order = SavedOrder();

        var dto = (await Handle(order.Id, BuyerId)).Data!;

        Assert.Equal("WaitingForPayment", dto.Status);
        Assert.Null(dto.PaymentId);
        Assert.Null(dto.DiscountRate);
        Assert.All(dto.Items, x => Assert.Equal(x.UnitPrice, x.DiscountedPrice));
    }

    [Fact]
    public async Task The_order_of_another_buyer_looks_like_an_unknown_order()
    {
        var order = SavedOrder();
        var unknownId = Guid.NewGuid();

        var ofAnotherBuyer = await Handle(order.Id, Guid.NewGuid());
        var unknown = await Handle(unknownId, BuyerId);

        Assert.Equal(HttpStatusCode.NotFound, ofAnotherBuyer.Status);
        Assert.Null(ofAnotherBuyer.Data);
        Assert.Equal(HttpStatusCode.NotFound, unknown.Status);
        Assert.Equal(unknown.Fail!.Title, ofAnotherBuyer.Fail!.Title);
        Assert.Equal(unknown.Fail.Detail!.Replace(unknownId.ToString(), order.Id.ToString()), ofAnotherBuyer.Fail.Detail);
    }
}
