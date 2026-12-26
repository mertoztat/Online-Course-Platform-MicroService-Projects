using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Categories.Create;

public static class CreateCategoryEndpoint
{
    public static RouteGroupBuilder CreateCategoryGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPost("/", async (CreateCategoryCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.Admin);

        return builder;
    }
}
