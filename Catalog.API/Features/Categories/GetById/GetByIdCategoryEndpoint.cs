using MediatR;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Categories.GetById;

public static class GetByIdCategoryEndpoint
{
    public static RouteGroupBuilder GetByIdCategoryGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetByIdCategoryQuery(id));
            return result.ToResult();
        });

        return builder;
    }
}
