namespace Basket.API.Constants;

public static class BasketConst
{
    // usage: string.Format(BasketConst.BasketCacheKey, userId) => "basket:3f2b..."
    public const string BasketCacheKey = "basket:{0}";

    // TODO: take the user id from the identity service once it exists, a fixed id is used for testing
    public static readonly Guid TestUserId = new("11111111-1111-1111-1111-111111111111");
}
