using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface IEnrollmentService
{
    Task<List<EnrollmentWithNameDto>> GetEnrollmentsAsync(CancellationToken ct);

    Task<IReadOnlyList<EnrollmentResponseDtos>> GetEnrollmentsByCourseAsync(int courseId, CancellationToken ct);
    Task<EnrollmentResponseDtos?> GetByIdAsync(int courseId, int id, CancellationToken ct);
    Task<EnrollmentResponseDtos> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);
    Task<bool> ExistsAsync(int StudentId, string CourseCode, CancellationToken ct);
    Task AddAsync(Enrollment enrollment, CancellationToken ct);
    Task<List<Enrollment>> GetByStudentIdAsync(int StudentId, CancellationToken ct);
    Task<bool> ApproveAsync(int id, CancellationToken ct);
}

