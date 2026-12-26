using System.Net;
using Catalog.API.Repositories;
using MediatR;
using MicroService.Shared;
using MicroService.Shared.Identity;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Features.Courses.Delete;

public record DeleteCourseCommand(Guid Id) : IRequestByServiceResult;

public class DeleteCourseCommandHandler(AppDbContext context, ICurrentUser currentUser)
    : IRequestHandler<DeleteCourseCommand, ServiceResult>
{
    public async Task<ServiceResult> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await context.Courses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return ServiceResult.ErrorAsNotFound();
        }

        if (course.UserId != currentUser.UserId && !currentUser.IsAdmin)
        {
            return ServiceResult.Error("Forbidden", HttpStatusCode.Forbidden,
                "Only the owner of the course or an admin can delete it");
        }

        context.Courses.Remove(course);
        await context.SaveChangesAsync(cancellationToken);

        return ServiceResult.SuccessAsNoContent();
    }
}
