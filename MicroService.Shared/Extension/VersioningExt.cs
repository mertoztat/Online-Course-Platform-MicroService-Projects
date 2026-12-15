using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;

namespace MicroService.Shared.Extension;

public static class VersioningExt
{
    public static IServiceCollection AddVersioningExt(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);

                // strict: a request without a version is rejected (the version lives in the url: api/v1/...)
                options.AssumeDefaultVersionWhenUnspecified = false;

                // adds api-supported-versions / api-deprecated-versions headers to the responses
                options.ReportApiVersions = true;

                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(options =>
            {
                // swagger document names: v1, v2 ...
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        return services;
    }
}
