using File.API.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MicroService.Shared.Identity;
using MicroService.Shared.Extension;

namespace File.API.Features.Files.Upload;

public static class UploadFileEndpoint
{
    public static RouteGroupBuilder UploadFileGroupItemEndpoint(this RouteGroupBuilder builder)
    {
        // the form field that holds the file has to be named "file"
        builder.MapPost("/", async (IFormFile file, IMediator mediator) =>
            {
                var result = await mediator.Send(new UploadFileCommand(file));
                return result.ToResult();
            })
            .RequireAuthorization(AuthPolicies.User)
            // the api is used with tokens, not with cookies, so the anti forgery check of the forms is not needed
            .DisableAntiforgery()
            // a bigger request is rejected (413) before it is read
            .WithMetadata(new RequestSizeLimitAttribute(FileConst.MaxRequestSizeInBytes));

        return builder;
    }
}
