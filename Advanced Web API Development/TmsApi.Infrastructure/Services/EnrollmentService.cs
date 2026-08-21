using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using Microsoft.Extensions.Logging;
using AutoMapper;

namespace TmsApi.Infrastructure.Services;

public class EnrollmentService(TmsDbContext dbContext, ILogger<EnrollmentService> logger, IMapper mapper) : IEnrollmentService
{
    public async Task<IReadOnlyList<EnrollmentResponseDtos>> GetEnrollmentsByCourseAsync(int courseId, CancellationToken ct)
    {
        IReadOnlyList<EnrollmentResponseDtos> all = await dbContext.Enrollments
                                                            .AsNoTracking()
                                                            .Where(e => e.CourseId == courseId)
                                                            .Select(e => new EnrollmentResponseDtos(e.Id, e.CourseId, e.StudentId, e.Status, e.EnrolledAt))
                                                            .ToListAsync();
        return all;
    }
    public Task<EnrollmentResponseDtos?> GetByIdAsync(int courseId, int id, CancellationToken ct) =>
        dbContext.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId && e.Id == id)
            .Select(e => new EnrollmentResponseDtos
            (
                e.Id,
                e.CourseId,
                e.StudentId,
                e.Status,
                e.EnrolledAt
            ))
            .FirstOrDefaultAsync(ct);
    public async Task<EnrollmentResponseDtos> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            StudentId = request.StudentId,
            CourseId = courseId,
            EnrolledAt = DateTime.UtcNow
        };
        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync(ct);
        logger.LogInformation("Student {StudentId} has enrolled to course {CourseID} successfully.", enrollment.StudentId, enrollment.CourseId);
        return (await GetByIdAsync(courseId, enrollment.Id, ct))!;
    }
    public Task<bool> ExistsAsync(int StudentId, string CourseCode, CancellationToken ct) =>
        dbContext.Enrollments
                    .AsNoTracking()
                    .Where(e => e.StudentId == StudentId && e.Course.Code == CourseCode)
                    .AnyAsync(ct);
    public async Task AddAsync(Enrollment enrollment, CancellationToken ct)
    {
        dbContext.Enrollments.Add(enrollment);
        await dbContext.SaveChangesAsync(ct);
    }
    public Task<List<Enrollment>> GetByStudentIdAsync(int StudentId, CancellationToken ct) =>
        dbContext.Enrollments
            .AsNoTracking()
            .Where(e => e.StudentId == StudentId)
            .ToListAsync(ct);
    public async Task<List<EnrollmentWithNameDto>> GetEnrollmentsAsync(CancellationToken ct)
    {
        var enrollments = await dbContext.Enrollments
                                            .AsNoTracking()
                                            .Select(e => new EnrollmentWithNameDto(e.Id, e.CourseId, e.StudentId, e.Student.Name, e.Course.Title, e.Status, e.EnrolledAt))
                                            .ToListAsync();
        return enrollments;
    }
    public async Task<bool> ApproveAsync(int id, CancellationToken ct)
    {
        var enrollment = await dbContext.Enrollments.FindAsync([id], ct);
        if (enrollment == null) return false;
        enrollment.Status = EnrollmentStatus.Approved;
        await dbContext.SaveChangesAsync(ct);
        return true;
    }
}
