using Discount.API.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Discount.API.Repositories;

public static class RepositoryExt
{
    public static IServiceCollection AddDatabaseServiceExt(this IServiceCollection services)
    {
        services.AddSingleton<IMongoClient>(provider =>
        {
            var mongoOptions = provider.GetRequiredService<IOptions<MongoOptions>>().Value;
            return new MongoClient(mongoOptions.ConnectionString);
        });

        services.AddDbContext<AppDbContext>((provider, options) =>
        {
            var mongoClient = provider.GetRequiredService<IMongoClient>();
            var mongoOptions = provider.GetRequiredService<IOptions<MongoOptions>>().Value;
            options.UseMongoDB(mongoClient, mongoOptions.DatabaseName);
        });

        return services;
    }
}
