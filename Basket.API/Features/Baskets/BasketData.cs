namespace Basket.API.Features.Baskets;

// the document stored in redis (as json) under the key "basket:{userId}"
public class BasketData
{
    public List<BasketItem> Items { get; set; } = [];
}
