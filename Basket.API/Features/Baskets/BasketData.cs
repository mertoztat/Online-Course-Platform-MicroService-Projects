using System.Text.Json.Serialization;

namespace Basket.API.Features.Baskets;

// the document stored in redis (as json) under the key "basket:{userId}"
public class BasketData
{
    public List<BasketItem> Items { get; set; } = [];

    // only one coupon can be applied to a basket; the coupon and its rate are changed through the methods below
    [JsonInclude]
    public string? Coupon { get; private set; }

    // percentage: 20 => 20% off
    [JsonInclude]
    public decimal? DiscountRate { get; private set; }

    // calculated values, they are not stored in redis
    [JsonIgnore]
    public bool IsApplyDiscount => Coupon is not null && DiscountRate is not null;

    // sum of the normal prices
    [JsonIgnore]
    public decimal TotalPrice => Items.Sum(x => x.CoursePrice);

    // sum of the discounted prices, items without a discounted price count with their normal price
    [JsonIgnore]
    public decimal TotalPriceWithAppliedDiscount => Items.Sum(x => x.PriceByApplyDiscountRate ?? x.CoursePrice);

    // replaces the current coupon (if any) and recalculates every item
    public void ApplyNewDiscount(string coupon, decimal discountRate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(coupon);

        if (discountRate is <= 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountRate), discountRate,
                "The discount rate must be greater than 0 and at most 100");
        }

        Coupon = coupon;
        DiscountRate = discountRate;

        ApplyAvailableDiscount();
    }

    // call it after the items changed (e.g. a new course was added) so the coupon is applied to every item
    public void ApplyAvailableDiscount()
    {
        if (!IsApplyDiscount)
        {
            return;
        }

        Items = Items.Select(x => x.ApplyDiscount(DiscountRate!.Value)).ToList();
    }

    public void ClearDiscount()
    {
        Coupon = null;
        DiscountRate = null;

        Items = Items.Select(x => x.ClearDiscount()).ToList();
    }
}
