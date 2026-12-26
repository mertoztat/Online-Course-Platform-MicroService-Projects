namespace Basket.API.Features.Baskets;

// PriceByApplyDiscountRate stays null until a discount is applied to the item
public record BasketItem(
    Guid CourseId,
    string CourseName,
    decimal CoursePrice,
    string? ImageUrl,
    decimal? PriceByApplyDiscountRate = null)
{
    // discountRate is a percentage: 20 => 20% off. The result is rounded to 2 decimals (0.005 rounds up).
    public BasketItem ApplyDiscount(decimal discountRate)
    {
        var discountedPrice = Math.Round(CoursePrice * (100 - discountRate) / 100, 2, MidpointRounding.AwayFromZero);

        return this with { PriceByApplyDiscountRate = discountedPrice };
    }

    public BasketItem ClearDiscount()
    {
        return this with { PriceByApplyDiscountRate = null };
    }
}
