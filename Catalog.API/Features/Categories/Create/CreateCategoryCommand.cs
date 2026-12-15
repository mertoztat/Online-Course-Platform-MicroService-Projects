using MicroService.Shared;

namespace Catalog.API.Features.Categories.Create;

// immutable
public record CreateCategoryCommand(string Name) : IRequestByServiceResult<CreateCategoryResponse>;
