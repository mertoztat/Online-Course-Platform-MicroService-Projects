using System.Text.Json;
using Basket.API.Constants;
using Basket.API.Features.Baskets;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Repositories;

public class RedisBasketStore(IDistributedCache distributedCache) : IBasketStore
{
    // TODO: take the user id from the identity service once it exists, this is the only place that needs to change
    private static string CacheKey => string.Format(BasketConst.BasketCacheKey, BasketConst.TestUserId);

    public async Task<BasketData?> GetAsync(CancellationToken cancellationToken)
    {
        var basketAsJson = await distributedCache.GetStringAsync(CacheKey, cancellationToken);

        return string.IsNullOrEmpty(basketAsJson)
            ? null
            : JsonSerializer.Deserialize<BasketData>(basketAsJson);
    }

    public async Task SaveAsync(BasketData basket, CancellationToken cancellationToken)
    {
        await distributedCache.SetStringAsync(CacheKey, JsonSerializer.Serialize(basket), cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        await distributedCache.RemoveAsync(CacheKey, cancellationToken);
    }
}
