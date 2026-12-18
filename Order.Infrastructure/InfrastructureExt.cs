using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Order.Infrastructure.Options;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure;

public static class InfrastructureExt
{
    public static IServiceCollection AddInfrastructureServiceExt(this IServiceCollection services)
    {
        services.AddOptions<PostgresOptions>()
            .BindConfiguration(nameof(PostgresOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<AppDbContext>((provider, options) =>
        {
            var postgresOptions = provider.GetRequiredService<IOptions<PostgresOptions>>().Value;
            // the names of the columns, keys and indexes are written in snake_case (buyer_id), the PostgreSQL way
            options.UseNpgsql(postgresOptions.ConnectionString).UseSnakeCaseNamingConvention();
        });

        return services;
    }
}
