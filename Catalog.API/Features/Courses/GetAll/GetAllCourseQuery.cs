using AutoMapper;
using Catalog.API.Features.Courses.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.GetAll;

public class GetAllCourseQuery : IRequestByServiceResult<List<CourseDto>>;

public class GetAllCourseQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetAllCourseQuery, ServiceResult<List<CourseDto>>>
{
    public async Task<ServiceResult<List<CourseDto>>> Handle(GetAllCourseQuery request,
        CancellationToken cancellationToken)
    {
        var courses = await context.Courses.AsNoTracking().ToListAsync(cancellationToken);

        // Mongo can't join collections, so the categories are loaded once (2 queries in total) and matched in memory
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
