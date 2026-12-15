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
        var courseDtos = mapper.Map<List<CourseDto>>(courses);

        return ServiceResult<List<CourseDto>>.SuccessAsOk(courseDtos);
    }
}
