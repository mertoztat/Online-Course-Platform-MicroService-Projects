using AutoMapper;
using Catalog.API.Features.Courses.Dtos;

namespace Catalog.API.Features.Courses;

public class CourseMapping : Profile
{
    public CourseMapping()
    {
        CreateMap<Course, CourseDto>().ReverseMap();
    }
}
