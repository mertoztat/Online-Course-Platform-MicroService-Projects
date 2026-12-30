using MassTransit;
using MicroService.Bus.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MicroService.Bus.Extension;

public static class MasstransitConfigurationExtension
{
    public static IServiceCollection AddMasstransitExt(this IServiceCollection services,
        Action<IBusRegistrationConfigurator>? registerConsumers = null)
    {
        services.AddOptions<BusOptions>()
            .BindConfiguration(nameof(BusOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddMassTransit(configurator =>
        {
            registerConsumers?.Invoke(configurator);

            configurator.UsingRabbitMq((context, rabbitMq) =>
            {
                var options = context.GetRequiredService<IOptions<BusOptions>>().Value;

                rabbitMq.Host(options.Address, options.Port, "/", host =>
                {
                    host.Username(options.UserName);
                    host.Password(options.Password);
                });

                rabbitMq.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
