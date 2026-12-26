using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.Delete;

public static class DeleteCourseEndpoint
{
    public static RouteGroupBuilder DeleteCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteCourseCommand(id));
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.User);

        return builder;
    }
}
