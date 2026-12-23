using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Order.Application.Contracts;
using Order.Application.Contracts.Persistence;
using Order.Infrastructure.Options;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Persistence.Repositories;
using Order.Infrastructure.Services;

namespace Order.Infrastructure;

public static class InfrastructureExt
{
    public static IServiceCollection AddInfrastructureServiceExt(this IServiceCollection services)
    {
        services.AddOptions<PostgresOptions>()
            .BindConfiguration(nameof(PostgresOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<PaymentOptions>()
            .BindConfiguration(nameof(PaymentOptions))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<PaymentOptions>, PaymentOptionsValidator>();

        services.AddDbContext<AppDbContext>((provider, options) =>
        {
            var postgresOptions = provider.GetRequiredService<IOptions<PostgresOptions>>().Value;
            // the names of the columns, keys and indexes are written in snake_case (buyer_id), the PostgreSQL way
            options.UseNpgsql(postgresOptions.ConnectionString).UseSnakeCaseNamingConvention();
        });

        // the clock of .NET (System.TimeProvider): the handlers ask it for the time, so a test can give them a fixed time
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IOrderCodeGenerator, OrderCodeGenerator>();
        services.AddSingleton<IIdGenerator, NewIdGenerator>();

        // IGenericRepository<PurchaseOrder> and any other IGenericRepository<T> are given by the same class
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
