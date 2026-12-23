using Microsoft.Extensions.Options;

namespace Payment.API.Options;

public static class OptionExt
{
    public static IServiceCollection AddOptionsExt(this IServiceCollection services)
    {
        services.AddOptions<PaymentProviderOptions>()
            .BindConfiguration(nameof(PaymentProviderOptions))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<PaymentProviderOptions>, PaymentProviderOptionsValidator>();

        return services;
    }
}
