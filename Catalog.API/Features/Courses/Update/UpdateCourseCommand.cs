using System.Net;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using MicroService.Shared.Identity;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.Update;

public record UpdateCourseCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    Guid CategoryId) : IRequestByServiceResult;

public class UpdateCourseCommandHandler(AppDbContext context, ICurrentUser currentUser)
    : IRequestHandler<UpdateCourseCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await context.Courses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        if (course.UserId != currentUser.UserId && !currentUser.IsAdmin)
        {
            return ServiceResult.Error("Forbidden", HttpStatusCode.Forbidden,
                "Only the owner of the course or an admin can change it");
        }

        var categoryExists = await context.Categories
            .AnyAsync(x => x.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return ServiceResult.Error("Category not found", HttpStatusCode.NotFound,
                $"The category with id {request.CategoryId} was not found");
        }

        var name = request.Name.Trim();

        var nameExists = await context.Courses
            .AnyAsync(x => x.Id != request.Id && x.CategoryId == request.CategoryId && x.Name == name,
                cancellationToken);

        if (nameExists)
        {
            return ServiceResult.Error("Course already exists", HttpStatusCode.BadRequest,
                $"The course name {name} already exists in this category");
        }

        course.Name = name;
        course.Description = request.Description.Trim();
        course.Price = request.Price;
        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            course.ImageUrl = request.ImageUrl.Trim();
        }

        course.CategoryId = request.CategoryId;

        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
