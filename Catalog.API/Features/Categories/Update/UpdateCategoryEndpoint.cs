using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Categories.Update;

public static class UpdateCategoryEndpoint
{
    public static RouteGroupBuilder UpdateCategoryGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapPut("/", async (UpdateCategoryCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.Admin);

        return builder;
    }
}
