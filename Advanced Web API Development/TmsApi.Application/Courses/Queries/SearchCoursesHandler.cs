using MediatR;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Queries;

public class SearchCoursesHandler(ICourseService courseService) : IRequestHandler<SearchCoursesQuery, List<CourseResponseDto>>
{
    public async Task<List<CourseResponseDto>> Handle(
        SearchCoursesQuery query,
        CancellationToken ct)
    {
        var courses = await courseService.SearchByTitle(query.term, ct);
        return courses;
    }
}