using Basket.API.Options;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;

namespace Basket.API.Repositories;

public static class RepositoryExt
{
    public static IServiceCollection AddRedisServiceExt(this IServiceCollection services)
    {
        services.AddStackExchangeRedisCache(_ => { });

        // the connection string comes from RedisOptions (user-secrets in development)
        services.AddOptions<RedisCacheOptions>()
            .Configure<IOptions<RedisOptions>>((cacheOptions, redisOptions) =>
            {
                cacheOptions.Configuration = redisOptions.Value.ConnectionString;
                cacheOptions.InstanceName = redisOptions.Value.InstanceName;
            });

        return services;
    }
}
