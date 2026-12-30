using System.Text.Json;
using Basket.API.Constants;
using Basket.API.Features.Baskets;
using MicroService.Shared.Identity;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Repositories;

public class RedisBasketStore(IDistributedCache distributedCache, ICurrentUser currentUser) : IBasketStore
{
    // every user has their own basket, the user id comes from the token
    private string CacheKey => KeyOf(currentUser.UserId);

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

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken)
    {
        await distributedCache.RemoveAsync(KeyOf(userId), cancellationToken);
    }

    private static string KeyOf(Guid userId) => string.Format(BasketConst.BasketCacheKey, userId);
}
