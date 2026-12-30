using File.API.Constants;
using File.API.Features.Files.Upload;
using File.API.Options;
using File.API.Repositories;
using MassTransit;
using Microsoft.Extensions.Options;
using MicroService.Bus.Commands;
using MicroService.Bus.Events;

namespace File.API.Consumers;

public class UploadCoursePictureCommandConsumer(
    IFileStore fileStore,
    IOptions<FileStorageOptions> options,
    ILogger<UploadCoursePictureCommandConsumer> logger)
    : IConsumer<UploadCoursePictureCommand>
{
    public async Task Consume(ConsumeContext<UploadCoursePictureCommand> context)
    {
        var message = context.Message;
        var extension = Path.GetExtension(message.FileName).ToLowerInvariant();

        if (message.Picture.Length > FileConst.MaxFileSizeInBytes
            || !FileConst.AllowedExtensions.Contains(extension)
            || !ImageSignature.Matches(extension, message.Picture))
        {
            logger.LogWarning("The picture of the course {CourseId} was rejected: {FileName}",
                message.CourseId, message.FileName);
            return;
        }

        var fileName = $"{context.MessageId ?? NewId.NextSequentialGuid()}{extension}";

        if (!fileStore.Exists(fileName))
        {
            using var content = new MemoryStream(message.Picture);
            await fileStore.SaveAsync(fileName, content, context.CancellationToken);
        }

        logger.LogInformation("The picture of the course {CourseId} was saved as {FileName}",
            message.CourseId, fileName);

        var imageUrl = $"{options.Value.PublicBaseUrl.TrimEnd('/')}{FileConst.PublicPath}/{fileName}";

        await context.Publish(new CoursePictureUploadedEvent(message.CourseId, imageUrl), context.CancellationToken);
    }
}
