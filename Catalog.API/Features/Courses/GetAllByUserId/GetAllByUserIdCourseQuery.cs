using AutoMapper;
using Catalog.API.Features.Courses.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.GetAllByUserId;

public record GetAllByUserIdCourseQuery(Guid UserId) : IRequestByServiceResult<List<CourseDto>>;

public class GetAllByUserIdCourseQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetAllByUserIdCourseQuery, ServiceResult<List<CourseDto>>>
{
    public async Task<ServiceResult<List<CourseDto>>> Handle(GetAllByUserIdCourseQuery request,
        CancellationToken cancellationToken)
    {
        var courses = await context.Courses
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        // Mongo can't join collections, so the categories are loaded once and matched in memory
        var categories = await context.Categories.AsNoTracking().ToListAsync(cancellationToken);
        var categoryById = categories.ToDictionary(x => x.Id);

        foreach (var course in courses)
        {
            if (categoryById.TryGetValue(course.CategoryId, out var category))
            {
                course.Category = category;
            }
        }

        var courseDtos = mapper.Map<List<CourseDto>>(courses);

        return ServiceResult<List<CourseDto>>.SuccessAsOk(courseDtos);
    }
}
