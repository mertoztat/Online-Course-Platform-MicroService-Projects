namespace Basket.API.Constants;

public static class BasketConst
{
    // usage: string.Format(BasketConst.BasketCacheKey, userId) => "basket:3f2b..."
    public const string BasketCacheKey = "basket:{0}";

    // a fixed id is used for testing until the identity service exists (see RedisBasketStore)
    public static readonly Guid TestUserId = new("11111111-1111-1111-1111-111111111111");
}
