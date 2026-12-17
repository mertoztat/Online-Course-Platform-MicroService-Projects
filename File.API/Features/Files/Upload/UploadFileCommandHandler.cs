using System.Net;
using File.API.Constants;
using File.API.Repositories;
using MassTransit;
using MediatR;
using MicroService.Shared;

namespace File.API.Features.Files.Upload;

public class UploadFileCommandHandler(IFileStore fileStore, IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<UploadFileCommand, ServiceResult<UploadFileResponse>>
{
    private const int SignatureLength = 12;

    public async Task<ServiceResult<UploadFileResponse>> Handle(UploadFileCommand request,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();

        await using var content = request.File.OpenReadStream();

        // the name and the content type are sent by the client, so the first bytes of the file are checked too
        var header = new byte[SignatureLength];
        var readLength = await content.ReadAtLeastAsync(header, SignatureLength, throwOnEndOfStream: false,
            cancellationToken);

        if (!ImageSignature.Matches(extension, header.AsSpan(0, readLength)))
        {
            return ServiceResult<UploadFileResponse>.Error("Invalid file content", HttpStatusCode.BadRequest,
                $"The content of the file is not a valid {extension} image");
        }

        content.Seek(0, SeekOrigin.Begin);

        // the name given by the client is never used: a generated name can't collide or point to another folder
        var fileName = $"{NewId.NextSequentialGuid()}{extension}";

        await fileStore.SaveAsync(fileName, content, cancellationToken);

        var httpRequest = httpContextAccessor.HttpContext!.Request;
        var url = $"{httpRequest.Scheme}://{httpRequest.Host}{FileConst.PublicPath}/{fileName}";

        return ServiceResult<UploadFileResponse>.SuccessAsCreated(new UploadFileResponse(fileName, url), url);
    }
}
