using MediatR;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Queries;

public class GetCourseByCodeHandler(ICachedCourseService cachedCourseService) : IRequestHandler<GetCourseByCodeQuery, CourseResponseDto>
{
    public async Task<CourseResponseDto> Handle(
        GetCourseByCodeQuery query,
        CancellationToken ct
    )
    {
        var Course = await cachedCourseService.GetCourseAsync(query.code, ct);
        return Course;
    }
}