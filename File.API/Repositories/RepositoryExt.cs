namespace File.API.Repositories;

public static class RepositoryExt
{
    public static IServiceCollection AddStorageServiceExt(this IServiceCollection services)
    {
        services.AddSingleton<IFileStore, LocalFileStore>();

        return services;
    }
}
