using MediatR;
using TmsApi.Application.Common;

namespace TmsApi.Application.Courses.Commands;

public record UpdateCourseCommand(
    CourseUpdateDto Course
) : IRequest<bool>;

public record CourseUpdateDto(
    int Id,
    string Code,
    string Title,
    int MaxCapacity
);