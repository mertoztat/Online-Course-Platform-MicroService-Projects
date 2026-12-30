using Order.Domain.Common;
using Order.Domain.Enums;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

// the order is the aggregate root: its lines (OrderItem) can only be reached and changed through it.
// Nothing can be set from outside, every change goes through a method that checks the rules.
// "PurchaseOrder" and not "Order": the root namespace of the service is also called "Order"
public sealed class PurchaseOrder : BaseEntity
{
    public const int CodeMaxLength = 20;

    public const int CouponCodeMaxLength = 10;

    private readonly List<OrderItem> _items = [];

    // for EF Core, it creates the object this way when it reads an order from the database
    private PurchaseOrder()
    {
    }

    public string Code { get; private set; } = default!;

    public Guid BuyerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public Address Address { get; private set; } = default!;

    public Percentage? DiscountRate { get; private set; }

    public string? CouponCode { get; private set; }

    public Guid? PaymentId { get; private set; }

    public DateTime Created { get; private set; }

    // the sum of the normal prices of the lines
    public decimal TotalPrice { get; private set; }

    // the sum of the discounted prices of the lines: the amount to pay.
    // Both totals are saved with the order, so the amount of an old order never changes, even if a rule changes later
    public decimal TotalPriceWithAppliedDiscount { get; private set; }

    // a read only view: the list itself can't be reached, so a line can't be added without the rules
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // the id, the code and the time come from outside: the domain doesn't generate random values or read the clock
    public static PurchaseOrder CreateUnPaid(Guid id, string code, Guid buyerId, Address address, DateTime createdUtc)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("The order id is required");
        }

        var orderCode = code?.Trim();

        if (string.IsNullOrEmpty(orderCode))
        {
            throw new DomainException("The order code is required");
        }

        if (orderCode.Length > CodeMaxLength)
        {
            throw new DomainException($"The order code can't be longer than {CodeMaxLength} characters");
        }

        if (buyerId == Guid.Empty)
        {
            throw new DomainException("The buyer id is required");
        }

        if (address is null)
        {
            throw new DomainException("The address is required");
        }

        // PostgreSQL (timestamptz) only accepts UTC times
        if (createdUtc.Kind != DateTimeKind.Utc)
        {
            throw new DomainException("The creation time must be in UTC");
        }

        return new PurchaseOrder
        {
            Id = id,
            Code = orderCode,
            BuyerId = buyerId,
            Address = address,
            Created = createdUtc,
            Status = OrderStatus.WaitingForPayment
        };
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice)
    {
        EnsureWaitingForPayment();

        // a course is bought once, so the same product can't be in the order twice
        if (_items.Any(x => x.ProductId == productId))
        {
            throw new DomainException("The product is already in the order");
        }

        var item = OrderItem.Create(productId, productName, unitPrice);

        // a line that rounds to 0 after the discount can't be the only one that is paid for
        EnsureAmountToPayIsPositive(_items.Sum(x => x.DiscountedPrice(DiscountRate)) + item.DiscountedPrice(DiscountRate));

        _items.Add(item);

        RecalculateTotals();
    }

    // a new discount replaces the old one
    public void ApplyDiscount(Percentage discountRate, string? couponCode = null)
    {
        EnsureWaitingForPayment();

        // a free order would never go to the payment service, so there is no such order
        if (discountRate.Value >= 100)
        {
            throw new DomainException("The discount must be less than 100%");
        }

        // rounding can bring the amount to 0 even with a smaller rate (1.00 with 99.60% is 0.004 = 0.00)
        if (_items.Count > 0)
        {
            EnsureAmountToPayIsPositive(_items.Sum(x => x.DiscountedPrice(discountRate)));
        }

        DiscountRate = discountRate;
        CouponCode = couponCode?.Trim();

        RecalculateTotals();
    }

    public void MarkAsPaid(Guid paymentId)
    {
        EnsureWaitingForPayment();

        if (_items.Count == 0)
        {
            throw new DomainException("An order without a line can't be paid");
        }

        if (paymentId == Guid.Empty)
        {
            throw new DomainException("The payment id is required");
        }

        Status = OrderStatus.Paid;
        PaymentId = paymentId;
    }

    public void Cancel()
    {
        EnsureWaitingForPayment();

        Status = OrderStatus.Cancelled;
    }

    // the one rule of all the methods above: only an order that is waiting for the payment can be changed
    private void EnsureWaitingForPayment()
    {
        if (Status != OrderStatus.WaitingForPayment)
        {
            throw new DomainException($"The order can't be changed because its status is {Status}");
        }
    }

    private static void EnsureAmountToPayIsPositive(decimal amountToPay)
    {
        if (amountToPay <= 0)
        {
            throw new DomainException("The amount to pay must be greater than 0");
        }
    }

    private void RecalculateTotals()
    {
        TotalPrice = _items.Sum(x => x.UnitPrice);
        TotalPriceWithAppliedDiscount = _items.Sum(x => x.DiscountedPrice(DiscountRate));
    }
}
