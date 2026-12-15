using Catalog.API.Features.Categories.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.GetAll;

public class GetAllCategoryQuery : IRequest<ServiceResult<List<CategoryDto>>>;

public class GetAllCategoryQueryHandler(AppDbContext context)
    : IRequestHandler<GetAllCategoryQuery, ServiceResult<List<CategoryDto>>>
{
    public async Task<ServiceResult<List<CategoryDto>>> Handle(GetAllCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var categoryDtos = await context.Categories
            .AsNoTracking()
            .Select(x => new CategoryDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);

        return ServiceResult<List<CategoryDto>>.SuccessAsOk(categoryDtos);
    }
}
