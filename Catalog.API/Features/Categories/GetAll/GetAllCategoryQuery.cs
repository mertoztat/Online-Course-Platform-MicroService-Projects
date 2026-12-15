using AutoMapper;
using Catalog.API.Features.Categories.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.GetAll;

public class GetAllCategoryQuery : IRequest<ServiceResult<List<CategoryDto>>>;

public class GetAllCategoryQueryHandler(AppDbContext context, IMapper mapper)
     : IRequestHandler<GetAllCategoryQuery, ServiceResult<List<CategoryDto>>>
{
    public async Task<ServiceResult<List<CategoryDto>>> Handle(GetAllCategoryQuery request,
        CancellationToken cancellationToken)
    {
        // Before using AutoMapper
        // var categoryDtos = await context.Categories
        //     .AsNoTracking()
        //     .Select(x => new CategoryDto(x.Id, x.Name))
        //     .ToListAsync(cancellationToken);
        
        //After using AutoMapper
        var categories = await context.Categories.AsNoTracking().ToListAsync(cancellationToken);
        var categoryDtos = mapper.Map<List<CategoryDto>>(categories);

        return ServiceResult<List<CategoryDto>>.SuccessAsOk(categoryDtos);
    }
}
