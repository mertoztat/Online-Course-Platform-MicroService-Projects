using MediatR;
using Microsoft.AspNetCore.Mvc;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses.Create;

public static class CreateCourseEndpoint
{
    public static RouteGroupBuilder CreateCourseGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async ([FromForm] string name, [FromForm] string description, [FromForm] decimal price,
            [FromForm] Guid categoryId, IFormFile? picture, IMediator mediator) =>
        {
            var command = new CreateCourseCommand(name, description, price, categoryId, picture);
            var result = await mediator.Send(command);
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.User)
        .DisableAntiforgery();

        return builder;
    }
}
