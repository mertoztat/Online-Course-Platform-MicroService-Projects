using System.Net;
using MicroService.Bus.Events;
using Microsoft.Extensions.Logging.Abstractions;
using Order.Application.Contracts.Baskets;
using Order.Application.Contracts.Payments;
using Order.Application.Features.Orders.Create;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;

namespace Order.Application.Tests.Features.Orders;

public class CreateOrderCommandHandlerTests
{
    private static readonly Guid OrderId = Guid.NewGuid();
    private static readonly Guid BuyerId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = new(2027, 1, 15, 10, 30, 0, TimeSpan.Zero);
    private static readonly Guid CSharpCourseId = Guid.NewGuid();
    private static readonly Guid DockerCourseId = Guid.NewGuid();

    private readonly FakeBasketService _basket = new();
    private readonly FakePaymentService _payment = new();
    private readonly FakeOrderRepository _orders = new();
    private readonly FakeUnitOfWork _unitOfWork;
    private readonly FakePublishEndpoint _bus = new();
    private readonly FakePendingPaymentSignal _signal = new();
    private QueueCodeGenerator _codes = new("1234567890");

    public CreateOrderCommandHandlerTests()
    {
        _unitOfWork = new FakeUnitOfWork(_orders);
    }

    private static CreateOrderCommand Command() =>
        new(BuyerId, new AddressDto("  Atatürk Cd. 5  ", "Kadıköy", "İstanbul", "34710"));

    private static BasketSnapshot TwoCourses(decimal? discountRate = null, string? couponCode = null) =>
        new([
            new BasketLine(CSharpCourseId, "C# Course", 100m),
            new BasketLine(DockerCourseId, "Docker Course", 50m)
        ], discountRate, couponCode);

    private Task<MicroService.Shared.ServiceResult<CreateOrderResponse>> Handle()
    {
        var handler = new CreateOrderCommandHandler(_basket, _payment, _orders, _unitOfWork,
            new FixedIdGenerator(OrderId), _codes, _bus, _signal, new FixedTimeProvider(Now),
            NullLogger<CreateOrderCommandHandler>.Instance);

        return handler.Handle(Command(), CancellationToken.None);
    }

    private void AssertNothingHappened()
    {
        Assert.Empty(_orders.Added);
        Assert.Empty(_unitOfWork.Saves);
        Assert.Empty(_payment.Requests);
        Assert.Empty(_bus.Published);
    }

    [Fact]
    public async Task Creates_a_paid_order_from_the_items_and_the_coupon_of_the_basket()
    {
        _basket.Basket = TwoCourses(discountRate: 20m);

        var result = await Handle();

        Assert.Equal(HttpStatusCode.Created, result.Status);
        var order = Assert.Single(_orders.Added);
        Assert.Equal(OrderId, order.Id);
        Assert.Equal("1234567890", order.Code);
        Assert.Equal(BuyerId, order.BuyerId);
        Assert.Equal(Now.UtcDateTime, order.Created);
        Assert.Equal(DateTimeKind.Utc, order.Created.Kind);
        Assert.Equal(new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710"), order.Address);
        Assert.Collection(order.Items,
            x => Assert.Equal((CSharpCourseId, "C# Course", 100m), (x.ProductId, x.ProductName, x.UnitPrice)),
            x => Assert.Equal((DockerCourseId, "Docker Course", 50m), (x.ProductId, x.ProductName, x.UnitPrice)));
        Assert.Equal(new Percentage(20m), order.DiscountRate);
        Assert.Equal(150m, order.TotalPrice);
        Assert.Equal(120m, order.TotalPriceWithAppliedDiscount);
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(_payment.PaymentId, order.PaymentId);
    }

    [Fact]
    public async Task Answers_the_order_and_where_it_is()
    {
        _basket.Basket = TwoCourses(discountRate: 20m);

        var result = await Handle();

        Assert.Equal(new CreateOrderResponse(OrderId, "1234567890", 150m, 120m), result.Data);
        Assert.Equal($"/api/v1/orders/{OrderId}", result.UrlAsCreated);
    }

    [Fact]
    public async Task Publishes_the_created_order_after_the_payment()
    {
        _basket.Basket = TwoCourses();

        await Handle();

        Assert.Equal(new OrderCreatedEvent(OrderId, BuyerId, null), Assert.Single(_bus.Published));
    }

    [Fact]
    public async Task Publishes_the_coupon_that_the_order_used()
    {
        _basket.Basket = TwoCourses(discountRate: 20m, couponCode: "SUMMER20");

        await Handle();

        Assert.Equal(new OrderCreatedEvent(OrderId, BuyerId, "SUMMER20"), Assert.Single(_bus.Published));
    }

    [Fact]
    public async Task Publishes_nothing_when_the_payment_fails()
    {
        _basket.Basket = TwoCourses();
        _payment.Fails = true;

        await Handle();

        Assert.Empty(_bus.Published);
    }

    [Fact]
    public async Task Wakes_the_payment_job_even_when_the_payment_fails()
    {
        _basket.Basket = TwoCourses();
        _payment.Fails = true;

        await Handle();

        Assert.Equal(1, _signal.Notifications);
    }

    [Fact]
    public async Task Reads_the_basket_of_the_buyer()
    {
        _basket.Basket = TwoCourses();

        await Handle();

        Assert.Equal(BuyerId, _basket.AskedBuyerId);
    }

    [Fact]
    public async Task Asks_the_payment_service_for_the_amount_to_pay()
    {
        _basket.Basket = TwoCourses(discountRate: 20m);

        await Handle();

        Assert.Equal(new PaymentRequest(OrderId, "1234567890", BuyerId, 120m), Assert.Single(_payment.Requests));
    }

    [Fact]
    public async Task Saves_the_order_before_the_payment_and_again_when_it_is_paid()
    {
        _basket.Basket = TwoCourses();

        await Handle();

        Assert.Collection(_unitOfWork.Saves,
            first => Assert.Equal([OrderStatus.WaitingForPayment], first),
            second => Assert.Equal([OrderStatus.Paid], second));
    }

    [Fact]
    public async Task Without_a_coupon_the_order_has_no_discount()
    {
        _basket.Basket = TwoCourses(discountRate: null);

        var result = await Handle();

        var order = Assert.Single(_orders.Added);
        Assert.Null(order.DiscountRate);
        Assert.Equal(150m, order.TotalPriceWithAppliedDiscount);
        Assert.Equal(150m, result.Data!.PaidAmount);
    }

    [Fact]
    public async Task An_empty_basket_is_refused_and_nothing_is_saved_or_paid()
    {
        _basket.Basket = BasketSnapshot.Empty;

        var result = await Handle();

        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        Assert.Equal("The basket is empty", result.Fail!.Title);
        AssertNothingHappened();
    }

    [Fact]
    public async Task An_unreachable_basket_service_is_a_temporary_failure_and_nothing_is_saved_or_paid()
    {
        _basket.Unavailable = true;

        var result = await Handle();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, result.Status);
        AssertNothingHappened();
    }

    [Fact]
    public async Task A_hundred_percent_coupon_is_refused_by_the_order_rules_and_nothing_is_saved_or_paid()
    {
        _basket.Basket = TwoCourses(discountRate: 100m);

        var result = await Handle();

        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        Assert.Equal("The discount must be less than 100%", result.Fail!.Detail);
        AssertNothingHappened();
    }

    [Fact]
    public async Task A_rate_that_is_not_a_percentage_is_refused_and_nothing_is_saved_or_paid()
    {
        _basket.Basket = TwoCourses(discountRate: 120m);

        var result = await Handle();

        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        AssertNothingHappened();
    }

    [Fact]
    public async Task A_code_that_is_taken_is_replaced_by_a_new_one()
    {
        _basket.Basket = TwoCourses();
        _orders.ExistingCodes.Add("1111111111");
        _codes = new QueueCodeGenerator("1111111111", "2222222222");

        await Handle();

        Assert.Equal("2222222222", Assert.Single(_orders.Added).Code);
        Assert.Equal(2, _orders.AnyCalls);
    }

    [Fact]
    public async Task When_every_code_is_taken_nothing_is_saved_or_paid()
    {
        _basket.Basket = TwoCourses();
        _orders.ExistingCodes.UnionWith(["1111111111", "2222222222", "3333333333"]);
        _codes = new QueueCodeGenerator("1111111111", "2222222222", "3333333333");

        var result = await Handle();

        Assert.Equal(HttpStatusCode.InternalServerError, result.Status);
        Assert.Equal(3, _orders.AnyCalls);
        AssertNothingHappened();
    }

    [Fact]
    public async Task When_the_payment_fails_the_order_stays_waiting_and_the_answer_says_which_order_it_is()
    {
        _basket.Basket = TwoCourses();
        _payment.Fails = true;

        var result = await Handle();

        Assert.Equal(HttpStatusCode.BadGateway, result.Status);
        Assert.Null(result.Data);
        Assert.Equal((int)HttpStatusCode.BadGateway, result.Fail!.Status);
        Assert.Equal(OrderId, result.Fail.Extensions["orderId"]);
        Assert.Equal("1234567890", result.Fail.Extensions["orderCode"]);

        var order = Assert.Single(_orders.Added);
        Assert.Equal(OrderStatus.WaitingForPayment, order.Status);
        Assert.Equal([OrderStatus.WaitingForPayment], Assert.Single(_unitOfWork.Saves));
    }
}
