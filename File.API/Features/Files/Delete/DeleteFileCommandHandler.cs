using System.Net;
using File.API.Repositories;
using MediatR;
using MicroService.Shared;

namespace File.API.Features.Files.Delete;

public class DeleteFileCommandHandler(IFileStore fileStore) : IRequestHandler<DeleteFileCommand, ServiceResult>
{
    public Task<ServiceResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        if (!fileStore.Exists(request.FileName))
        {
            return Task.FromResult(ServiceResult.Error("File not found", HttpStatusCode.NotFound,
                $"The file {request.FileName} was not found"));
        }

        fileStore.Delete(request.FileName);

        return Task.FromResult(ServiceResult.SuccessAsNoContent());
    }
}
