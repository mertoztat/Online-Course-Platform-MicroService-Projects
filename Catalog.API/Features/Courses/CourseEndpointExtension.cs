using Catalog.API.Features.Courses.Create;
using Catalog.API.Features.Courses.Delete;
using Catalog.API.Features.Courses.GetAll;
using Catalog.API.Features.Courses.GetAllByUserId;
using Catalog.API.Features.Courses.GetById;
using Catalog.API.Features.Courses.Update;
using MicroService.Shared.Extension;

namespace Catalog.API.Features.Courses;

public static class CourseEndpointExtension
{
    public static void AddCourseGroupEndpointExtension(this WebApplication app)
    {
        app.MapVersionedGroup("Courses")
            // every endpoint of the group needs a valid token (default scheme: Bearer)
            .RequireAuthorization()
            .CreateCourseGroupItemEndpoint()
            .GetAllCourseGroupItemEndpoint()
            .GetByIdCourseGroupItemEndpoint()
            .GetAllByUserIdCourseGroupItemEndpoint()
            .UpdateCourseGroupItemEndpoint()
            .DeleteCourseGroupItemEndpoint();
    }
}
