using MediatR;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.GetById;

public static class GetByIdCourseEndpoint
{
    public static RouteGroupBuilder GetByIdCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetByIdCourseQuery(id));
            return result.ToResult();
        });

        return builder;
    }
}
