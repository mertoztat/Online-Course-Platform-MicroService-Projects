using System.Net;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.Update;

public record UpdateCourseCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    Guid CategoryId) : IRequestByServiceResult;

public class UpdateCourseCommandHandler(AppDbContext context)
    : IRequestHandler<UpdateCourseCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        // 1) the course must exist
        var course = await context.Courses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        // 2) the (new) category must exist
        var categoryExists = await context.Categories
            .AnyAsync(x => x.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return ServiceResult.Error("Category not found", HttpStatusCode.NotFound,
                $"The category with id {request.CategoryId} was not found");
        }

        // 3) another course (different id) must not use this name in the same category
        var name = request.Name.Trim();

        var nameExists = await context.Courses
            .AnyAsync(x => x.Id != request.Id && x.CategoryId == request.CategoryId && x.Name == name,
                cancellationToken);

        if (nameExists)
        {
            return ServiceResult.Error("Course already exists", HttpStatusCode.BadRequest,
                $"The course name {name} already exists in this category");
        }

        // 4) update
        course.Name = name;
        course.Description = request.Description.Trim();
        course.Price = request.Price;
        course.ImageUrl =request.ImageUrl?.Trim();
        course.CategoryId = request.CategoryId;

        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
