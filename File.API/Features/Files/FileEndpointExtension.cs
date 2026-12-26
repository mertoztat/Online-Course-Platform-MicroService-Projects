using File.API.Features.Files.Delete;
using File.API.Features.Files.Upload;
using MicroService.Shared.Extension;

namespace File.API.Features.Files;

public static class FileEndpointExtension
{
    public static void AddFileGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Files")
            // every endpoint of the group needs a valid token (default scheme: Bearer)
            .RequireAuthorization()
            .UploadFileGroupItemEndpoint()
            .DeleteFileGroupItemEndpoint();
    }
}
