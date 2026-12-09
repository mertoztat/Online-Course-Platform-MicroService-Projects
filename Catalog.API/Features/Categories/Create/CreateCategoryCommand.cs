using MediatR;
using MicroService.Shared;

namespace Catalog.API.Features.Categories.Create;

// immutable 
public record CreateCategoryCommand(string Name) : IRequest<ServiceResult<CreateCategoryResponse>>;
