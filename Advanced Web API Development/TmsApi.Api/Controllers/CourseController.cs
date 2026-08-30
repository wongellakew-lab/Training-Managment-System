using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Domain.Entities;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Route("api/[controller]")]
[Authorize(Roles = "Instructor,Admin")]
[Tags("Courses")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CourseController(ICourseService CourseService, LinkGenerator linkGenerator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by ID")]
    [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await CourseService.GetByIdAsync(id, ct);
        if (course is null) return NotFound();

        var SelfPath = linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id });
        var EnrollmentPath = linkGenerator.GetPathByName(HttpContext, "ListCourseEnrollments", new { courseId = id });

        var links = new List<LinkDto>
        {
            new(SelfPath!, "self", "GET"),
            new(SelfPath!, "update", "PUT"),
            new(SelfPath!, "delete", "DELETE"),
            new(EnrollmentPath!, "enrollments", "GET")
        };

        if (course.EnrollmentCount < course.MaxCapacity)
        {
            links.Add(new(EnrollmentPath!, "enroll", "POST"));
        }

        var detailDto = new CourseDetailDto
        {
            Id = course.Id,
            Code = course.Code,
            Title = course.Title,
            MaxCapacity = course.MaxCapacity,
            EnrollmentCount = course.EnrollmentCount,
            Links = links
        };
        return Ok(detailDto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Create a new course")]
    [EndpointDescription("Creates a course with a unique code. Returns 409 if the course code already exists.")]
    public async Task<IActionResult> CreateCoures(CreateCourseRequest request, CancellationToken ct)
    {
        var duplicate = await CourseService.CodeExistsAsync(request.Code, ct);

        if (duplicate)
            return Conflict(new ProblemDetails
            {
                Title = "Course code already exists",
                Detail = $"A course with code '{request.Code}' is already registered.",
                Status = StatusCodes.Status409Conflict
            });
        var NewCourse = await CourseService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetCourseById), new { id = NewCourse.Id }, NewCourse);
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
    [EndpointSummary("List courses with Pagination")]
    [EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
    public async Task<IActionResult> GetCourses(
        [FromQuery] PagedRequest request, CancellationToken ct)
    {
        var result = await CourseService.GetCoursesAsync(request, ct);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCourse(
        int id,
        [FromBody] UpdateCourseDto dto,
        [FromServices] TmsDbContext context,
        [FromServices] IAuthorizationService authorizationService,
        CancellationToken ct = default)
    {
        var course = await context.Courses.FindAsync([id], ct);
        if (course == null) return NotFound();

        var authResult = await authorizationService.AuthorizeAsync(User, course, "CanEditCourse");
        if (!authResult.Succeeded)
        {
            return Forbid(); // 403 Forbidden when caller doesn't own the resource
        }

        course.Title = dto.Title;
        await context.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteCourse(int id, [FromServices] TmsDbContext dbContext, CancellationToken ct)
    {
        var course = await dbContext.Courses.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id, ct);
        if (course is null) return NotFound();

        if (course.Enrollments.Count != 0)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Cannot delete course",
                Detail = "Cannot delete course: active student enrollments exist.",
                Status = StatusCodes.Status409Conflict,
                Type = "https://tms.local/errors/conflict"
            });
        }

        dbContext.Courses.Remove(course);
        await dbContext.SaveChangesAsync(ct);
        return NoContent();
    }
}

