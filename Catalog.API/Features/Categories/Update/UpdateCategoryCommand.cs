using System.Net;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.Update;

public record UpdateCategoryCommand(Guid Id, string Name) : IRequestByServiceResult;

public class UpdateCategoryCommandHandler(AppDbContext context)
    : IRequestHandler<UpdateCategoryCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (category is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        // another category (different id) must not already use this name
        var nameExists = await context.Categories
            .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, cancellationToken);

        if (nameExists)
        {
            return ServiceResult.Error("Category already exists", HttpStatusCode.BadRequest,
                $"The category name {request.Name} already exists");
        }

        category.Name = request.Name;
        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
