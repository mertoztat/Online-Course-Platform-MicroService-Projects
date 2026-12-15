using MediatR;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.GetAll;

public static class GetAllCourseEndpoint
{
    public static RouteGroupBuilder GetAllCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllCourseQuery());
            return result.ToResult();
        });

        return builder;
    }
}
