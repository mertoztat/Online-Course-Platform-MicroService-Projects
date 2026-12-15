using System.Net;
using AutoMapper;
using Catalog.API.Features.Categories.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Categories.GetById;

public record GetByIdCategoryQuery(Guid Id) : IRequest<ServiceResult<CategoryDto>>;

public class GetByIdCategoryQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetByIdCategoryQuery, ServiceResult<CategoryDto>>
{
    public async Task<ServiceResult<CategoryDto>> Handle(GetByIdCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (category is null)
        {
            return ServiceResult<CategoryDto>.Error("Category not found", HttpStatusCode.NotFound,
                $"The category with id {request.Id} was not found");
        }

        var categoryDto = mapper.Map<CategoryDto>(category);

        return ServiceResult<CategoryDto>.SuccessAsOk(categoryDto);
    }
}
