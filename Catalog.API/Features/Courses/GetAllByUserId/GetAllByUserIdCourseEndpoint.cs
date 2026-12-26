using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.GetAllByUserId;

public static class GetAllByUserIdCourseEndpoint
{
    public static RouteGroupBuilder GetAllByUserIdCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/user/{userId:guid}", async (Guid userId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllByUserIdCourseQuery(userId));
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.User);

        return builder;
    }
}
