using MicroService.Shared.Clients;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace MicroService.Shared.Extension;

public static class ServiceClientExt
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public static IHttpClientBuilder AddServiceClientExt<TClient, TOptions>(this IServiceCollection services)
        where TClient : class
        where TOptions : ServiceApiOptions
    {
        services.AddOptions<TOptions>()
            .BindConfiguration(typeof(TOptions).Name)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services.AddRefitClient<TClient>()
            .ConfigureHttpClient((provider, client) =>
            {
                client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<TOptions>>().Value.BaseUrl);
                client.Timeout = Timeout;
            });
    }
}
