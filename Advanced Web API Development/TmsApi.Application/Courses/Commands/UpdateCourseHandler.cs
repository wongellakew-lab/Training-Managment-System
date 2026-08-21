using MediatR;
using TmsApi.Application.Courses.Commands;
using TmsApi.Application.Interfaces;

public class UpdateCourseHandler(
    ICourseService courseService,
    ICachedCourseService cachedCourseService
) : IRequestHandler<UpdateCourseCommand, bool>
{
    public async Task<bool> Handle(UpdateCourseCommand command, CancellationToken ct)
    {
        await courseService.UpdateAsync(command.Course, ct);
        await cachedCourseService.InvalidateCourseCacheAsync(ct);
        return true;
    }
}