using Catalog.API.Repositories;
using MassTransit;
using MicroService.Bus.Events;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Consumers;

public class CoursePictureUploadedEventConsumer(
    AppDbContext dbContext,
    ILogger<CoursePictureUploadedEventConsumer> logger)
    : IConsumer<CoursePictureUploadedEvent>
{
    public async Task Consume(ConsumeContext<CoursePictureUploadedEvent> context)
    {
        var message = context.Message;
        var course = await dbContext.Courses.FirstOrDefaultAsync(x => x.Id == message.CourseId, context.CancellationToken);

        if (course is null)
        {
            logger.LogWarning("The picture arrived for a course that does not exist: {CourseId}", message.CourseId);
            return;
        }

        course.ImageUrl = message.ImageUrl;
        await dbContext.SaveChangesAsync(context.CancellationToken);

        logger.LogInformation("The picture of the course {CourseId} was set to {ImageUrl}", course.Id, course.ImageUrl);
    }
}
