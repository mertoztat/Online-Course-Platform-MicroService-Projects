using System.Net;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.Delete;

public record DeleteCategoryCommand(Guid Id) : IRequestByServiceResult;

public class DeleteCategoryCommandHandler(AppDbContext context)
    : IRequestHandler<DeleteCategoryCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (category is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        // a category that still has courses can't be deleted, otherwise the courses would be orphaned
        var hasCourses = await context.Courses.AnyAsync(x => x.CategoryId == request.Id, cancellationToken);

        if (hasCourses)
        {
            return ServiceResult.Error("Category has courses", HttpStatusCode.BadRequest,
                $"The category with id {request.Id} can't be deleted because it still has courses");
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
