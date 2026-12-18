using Order.Domain.Common;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

// one line of an order. It is a copy of the product as it was at the time of the order (name and price),
// so a later change of the product never changes an old order.
// Only the order can create a line (Create is internal), nobody else can put a line in the system
public sealed class OrderItem : BaseEntity
{
    // public: the database column of the infrastructure layer and the validators of the application layer use the same limit
    public const int ProductNameMaxLength = 200;

    // for EF Core, it creates the object this way when it reads a line from the database
    private OrderItem()
    {
    }

    public Guid ProductId { get; private set; }

    public string ProductName { get; private set; } = default!;

    public decimal UnitPrice { get; private set; }

    internal static OrderItem Create(Guid productId, string productName, decimal unitPrice)
    {
        if (productId == Guid.Empty)
        {
            throw new DomainException("The product id is required");
        }

        var name = productName?.Trim();

        if (string.IsNullOrEmpty(name))
        {
            throw new DomainException("The product name is required");
        }

        if (name.Length > ProductNameMaxLength)
        {
            throw new DomainException($"The product name can't be longer than {ProductNameMaxLength} characters");
        }

        if (unitPrice <= 0)
        {
            throw new DomainException("The unit price must be greater than 0");
        }

        if (unitPrice != Math.Round(unitPrice, 2))
        {
            throw new DomainException("The unit price can have at most 2 decimal places");
        }

        return new OrderItem { ProductId = productId, ProductName = name, UnitPrice = unitPrice };
    }

    // the price after the discount, rounded to 2 decimals per line (0.005 rounds up): the same rule as the basket
    public decimal DiscountedPrice(Percentage? discountRate)
    {
        if (discountRate is null)
        {
            return UnitPrice;
        }

        return Math.Round(UnitPrice * (100 - discountRate.Value.Value) / 100, 2, MidpointRounding.AwayFromZero);
    }
}
