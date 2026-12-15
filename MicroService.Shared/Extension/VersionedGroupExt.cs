using Asp.Versioning;
using Asp.Versioning.Builder;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MicroService.Shared.Extension;

public static class VersionedGroupExt
{
    // app.MapVersionedGroup("Courses")      => api/v1/courses   (swagger tag: Courses)
    // app.MapVersionedGroup("Courses", 2.0) => api/v2/courses
    // The same name is shared by all versions, so swagger shows them as one API with several versions.
    public static RouteGroupBuilder MapVersionedGroup(this IEndpointRouteBuilder app, string name,
        double version = 1.0)
    {
        return app.NewVersionedApi(name)
            .MapGroup($"api/v{{version:apiVersion}}/{name.ToLowerInvariant()}")
            .HasApiVersion(new ApiVersion(version))
            .WithTags(name);
    }
}
