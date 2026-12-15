using System.Net;
using AutoMapper;
using Catalog.API.Features.Courses.Dtos;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.GetById;

public record GetByIdCourseQuery(Guid Id) : IRequestByServiceResult<CourseDto>;

public class GetByIdCourseQueryHandler(AppDbContext context, IMapper mapper)
    : IRequestHandler<GetByIdCourseQuery, ServiceResult<CourseDto>>
{
    public async Task<ServiceResult<CourseDto>> Handle(GetByIdCourseQuery request,
        CancellationToken cancellationToken)
    {
        var course = await context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return ServiceResult<CourseDto>.Error("Course not found", HttpStatusCode.NotFound,
                $"The course with id {request.Id} was not found");
        }

        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == course.CategoryId, cancellationToken);

        if (category is not null)
        {
            course.Category = category;
        }

        var courseDto = mapper.Map<CourseDto>(course);

        return ServiceResult<CourseDto>.SuccessAsOk(courseDto);
    }
}
