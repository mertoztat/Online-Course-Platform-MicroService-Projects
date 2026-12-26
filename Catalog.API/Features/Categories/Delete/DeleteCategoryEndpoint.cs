using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Categories.Delete;

public static class DeleteCategoryEndpoint
{
    public static RouteGroupBuilder DeleteCategoryGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteCategoryCommand(id));
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.Admin);

        return builder;
    }
}
