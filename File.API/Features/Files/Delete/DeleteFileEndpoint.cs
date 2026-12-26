using MediatR;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace File.API.Features.Files.Delete;

public static class DeleteFileEndpoint
{
    public static RouteGroupBuilder DeleteFileGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapDelete("/{fileName}", async (string fileName, IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteFileCommand(fileName));
            return result.ToResult();
        })
        .RequireAuthorization(AuthPolicies.Admin);

        return builder;
    }
}
