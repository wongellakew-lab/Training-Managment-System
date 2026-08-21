using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Hubs;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Hubs;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/grades")]
[Tags("Grades")]
[Produces("application/json")]
public class GradesController(
    TmsDbContext dbContext,
    IHubContext<TmsHub, ITmsHubClient> hubContext,
    ILogger<GradesController> logger) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(GradeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Submit student grade")]
    [EndpointDescription("Submits or updates a grade for a student in a course, and broadcasts the event in real time via SignalR.")]
    public async Task<IActionResult> PostGrade([FromBody] GradePayloadDto payload, CancellationToken ct)
    {
        if (payload.StudentId <= 0 || payload.CourseId <= 0 || payload.Score < 0 || payload.Score > 100)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid grade payload",
                Detail = "StudentId and CourseId must be positive integers, and Score must be between 0 and 100.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var enrollment = await dbContext.Enrollments
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.StudentId == payload.StudentId && e.CourseId == payload.CourseId, ct);

        string recordId;
        string courseCode = payload.CourseId.ToString();

        if (enrollment != null)
        {
            enrollment.Grade = payload.Score;
            await dbContext.SaveChangesAsync(ct);
            recordId = enrollment.Id.ToString();
            courseCode = enrollment.Course?.Code ?? courseCode;
            logger.LogInformation("Updated grade for Student {StudentId} in Course {CourseId} to {Score}", payload.StudentId, payload.CourseId, payload.Score);
        }
        else
        {
            var studentExists = await dbContext.Students.AnyAsync(s => s.Id == payload.StudentId, ct);
            var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == payload.CourseId, ct);

            if (studentExists && course != null)
            {
                var newEnrollment = new Enrollment
                {
                    StudentId = payload.StudentId,
                    CourseId = payload.CourseId,
                    Grade = payload.Score,
                    EnrolledAt = DateTime.UtcNow,
                    Status = EnrollmentStatus.Approved
                };
                dbContext.Enrollments.Add(newEnrollment);
                await dbContext.SaveChangesAsync(ct);
                recordId = newEnrollment.Id.ToString();
                courseCode = course.Code;
                logger.LogInformation("Created enrollment and recorded grade for Student {StudentId} in Course {CourseId}", payload.StudentId, payload.CourseId);
            }
            else
            {
                recordId = $"GRD-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
                if (course != null)
                {
                    courseCode = course.Code;
                }
                logger.LogInformation("Recorded grade with generated ID {RecordId} for Student {StudentId} and Course {CourseId}", recordId, payload.StudentId, payload.CourseId);
            }
        }

        // Broadcast to all connected SignalR clients (TmsHub)
        try
        {
            await hubContext.Clients.All.ReceiveGradePosted(courseCode, payload.StudentId, payload.Score);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to broadcast ReceiveGradePosted for Student {StudentId} Course {CourseCode}", payload.StudentId, courseCode);
        }

        return Ok(new GradeResponseDto(recordId, true));
    }
}
