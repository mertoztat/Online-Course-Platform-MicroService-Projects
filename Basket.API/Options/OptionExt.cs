namespace Basket.API.Options;

public static class OptionExt
{
    public static IServiceCollection AddOptionsExt(this IServiceCollection services)
    {
        services.AddOptions<RedisOptions>()
            .BindConfiguration(nameof(RedisOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
