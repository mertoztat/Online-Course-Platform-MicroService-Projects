using System.Net;
using Catalog.API.Repositories;
using MassTransit;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.Create;

public class CreateCourseCommandHandler(AppDbContext context)
    : IRequestHandler<CreateCourseCommand, ServiceResult<CreateCourseResponse>>
{
    public async Task<ServiceResult<CreateCourseResponse>> Handle(CreateCourseCommand request,
        CancellationToken cancellationToken)
    {
        // 1) the category must exist
        var categoryExists = await context.Categories
            .AnyAsync(x => x.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return ServiceResult<CreateCourseResponse>.Error("Category not found", HttpStatusCode.NotFound,
                $"The category with id {request.CategoryId} was not found");
        }

        // 2) the same course name can't be used twice inside the same category
        var name = request.Name.Trim();

        var courseExists = await context.Courses
            .AnyAsync(x => x.CategoryId == request.CategoryId && x.Name == name, cancellationToken);

        if (courseExists)
        {
            return ServiceResult<CreateCourseResponse>.Error("Course already exists", HttpStatusCode.BadRequest,
                $"The course name {name} already exists in this category");
        }

        // 3) create
        var course = new Course
        {
            Id = NewId.NextSequentialGuid(),
            Name = name,
            Description = request.Description.Trim(),
            Price = request.Price,
            ImageUrl = request.ImageUrl?.Trim(),
            CategoryId = request.CategoryId,
            CreatedDate = DateTime.UtcNow,
            // TODO: take UserId from the authenticated user once identity is added
            UserId = Guid.Empty,
            Feature = new Feature { Duration = 0, Rating = 0, EducatorName = string.Empty }
        };

        await context.Courses.AddAsync(course, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CreateCourseResponse>.SuccessAsCreated(new CreateCourseResponse(course.Id),
            $"/api/courses/{course.Id}");
    }
}
