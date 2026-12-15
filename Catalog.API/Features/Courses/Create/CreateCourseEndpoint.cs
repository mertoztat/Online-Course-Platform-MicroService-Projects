using MediatR;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.Create;

public static class CreateCourseEndpoint
{
    public static RouteGroupBuilder CreateCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreateCourseCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        });

        return builder;
    }
}
