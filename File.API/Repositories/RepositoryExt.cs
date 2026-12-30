using File.API.Options;

namespace File.API.Repositories;

public static class RepositoryExt
{
    public static IServiceCollection AddStorageServiceExt(this IServiceCollection services)
    {
        services.AddOptions<FileStorageOptions>()
            .BindConfiguration(nameof(FileStorageOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IFileStore, LocalFileStore>();

        return services;
    }
}
