using MicroService.Shared;

namespace Catalog.API.Features.Courses.Create;

// immutable
public record CreateCourseCommand(
    string Name,
    string Description,
    decimal Price,
    Guid CategoryId,
    IFormFile? Picture) : IRequestByServiceResult<CreateCourseResponse>;
