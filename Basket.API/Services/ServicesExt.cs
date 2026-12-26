using Basket.API.Options;
using MicroService.Shared.Clients;
using MicroService.Shared.Extension;

namespace Basket.API.Services;

public static class ServicesExt
{
    // catalog and discount are protected: the token of the incoming request is sent on to them
    public static IServiceCollection AddServiceClientsExt(this IServiceCollection services)
    {
        services.AddTransient<ForwardTokenHandler>();

        services.AddServiceClientExt<ICatalogApi, CatalogApiOptions>()
            .AddHttpMessageHandler<ForwardTokenHandler>();

        services.AddServiceClientExt<IDiscountApi, DiscountApiOptions>()
            .AddHttpMessageHandler<ForwardTokenHandler>();

        return services;
    }
}
