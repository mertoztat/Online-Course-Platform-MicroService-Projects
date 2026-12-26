using Refit;

namespace Basket.API.Services;

public interface ICatalogApi
{
    [Get("/api/v1/courses/{id}")]
    Task<IApiResponse<CourseResponse>> GetCourseAsync(Guid id, CancellationToken cancellationToken);
}

// only the fields the basket needs, the catalog answers them inside "data"
public record CourseResponse(CourseBody? Data);

public record CourseBody(Guid Id, string Name, decimal Price, string? ImageUrl);
