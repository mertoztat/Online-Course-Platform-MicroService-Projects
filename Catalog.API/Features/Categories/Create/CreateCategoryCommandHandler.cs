using System.Net;
using Catalog.API.Repositories;
using MassTransit;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.Create;

public class
    CreateCategoryCommandHandler(AppDbContext appDbContext) : IRequestHandler<CreateCategoryCommand, ServiceResult<CreateCategoryResponse>>
{
    public async Task<ServiceResult<CreateCategoryResponse>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var existCategory = await appDbContext.Categories.AnyAsync(x => x.Name == request.Name, cancellationToken: cancellationToken);

        if (existCategory)
        {
             return ServiceResult<CreateCategoryResponse>
                .Error("Category already exists", HttpStatusCode.BadRequest, $"The category name {request.Name} already exists");
        }

        var category = new Category()
        {
            Name = request.Name,
            Id = NewId.NextSequentialGuid()
        };
        await appDbContext.AddAsync(category, cancellationToken);
        await appDbContext.SaveChangesAsync(cancellationToken);

        return ServiceResult<CreateCategoryResponse>.SuccessAsCreated(new CreateCategoryResponse(category.Id),
            "<empty>");


    }
}

 