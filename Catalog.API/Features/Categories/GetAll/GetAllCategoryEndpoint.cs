using MediatR;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Categories.GetAll;

public static class GetAllCategoryEndpoint
{
    public static RouteGroupBuilder GetAllCategoryGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetAllCategoryQuery());
            return result.ToResult();
        });

        return builder;
    }
}
