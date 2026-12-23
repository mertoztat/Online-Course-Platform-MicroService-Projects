using Payment.API.Repositories;

namespace Payment.API;

public static class PaymentServiceExt
{
    public static IServiceCollection AddPaymentServiceExt(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPaymentStore, InMemoryPaymentStore>();

        return services;
    }
}
