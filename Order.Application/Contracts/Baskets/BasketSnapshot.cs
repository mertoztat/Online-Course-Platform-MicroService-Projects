namespace Order.Application.Contracts.Baskets;

// the basket as the order service needs it: what is bought and the discount rate. The basket service calls a product
// a course, the order service doesn't care: the translation is done where the basket is read
public record BasketSnapshot(IReadOnlyList<BasketLine> Lines, decimal? DiscountRate, string? CouponCode = null)
{
    public static BasketSnapshot Empty { get; } = new([], null);
}

// UnitPrice is the normal price: the order applies the discount rate itself, with the rules of the order
public record BasketLine(Guid ProductId, string ProductName, decimal UnitPrice);
