using System.Net;
using Catalog.API.Repositories;
using MassTransit;
using MediatR;
using MicroService.Bus.Commands;
using MicroService.Shared;
using MicroService.Shared.Identity;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.Create;

public class CreateCourseCommandHandler(AppDbContext context, ICurrentUser currentUser,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<CreateCourseCommand, ServiceResult<CreateCourseResponse>>
{
    public async Task<ServiceResult<CreateCourseResponse>> Handle(CreateCourseCommand request,
        CancellationToken cancellationToken)
    {
        var categoryExists = await context.Categories
            .AnyAsync(x => x.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return ServiceResult<CreateCourseResponse>.Error("Category not found", HttpStatusCode.NotFound,
                $"The category with id {request.CategoryId} was not found");
        }

        var name = request.Name.Trim();

        var courseExists = await context.Courses
            .AnyAsync(x => x.CategoryId == request.CategoryId && x.Name == name, cancellationToken);

        if (courseExists)
        {
            return ServiceResult<CreateCourseResponse>.Error("Course already exists", HttpStatusCode.BadRequest,
                $"The course name {name} already exists in this category");
        }

        var course = new Course
        {
            Id = NewId.NextSequentialGuid(),
            Name = name,
            Description = request.Description.Trim(),
            Price = request.Price,
            CategoryId = request.CategoryId,
            CreatedDate = DateTime.UtcNow,
            UserId = currentUser.UserId,
            Feature = new Feature { Duration = 0, Rating = 0, EducatorName = string.Empty }
        };

        await context.Courses.AddAsync(course, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        if (request.Picture is not null)
        {
            using var memoryStream = new MemoryStream();
            await request.Picture.CopyToAsync(memoryStream, cancellationToken);

            var uploadCommand = new UploadCoursePictureCommand(course.Id, memoryStream.ToArray(),
                request.Picture.FileName);

            await publishEndpoint.Publish(uploadCommand, cancellationToken);
        }

        return ServiceResult<CreateCourseResponse>.SuccessAsCreated(new CreateCourseResponse(course.Id),
            $"/api/courses/{course.Id}");
    }
}
