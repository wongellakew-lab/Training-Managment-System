using TmsApi.Domain.Entities;

namespace TmsApi.Application.DTOs;

public record EnrollmentResponseDtos(
    int Id,
    int CourseId,
    int StudentId,
    EnrollmentStatus Status,
    DateTime EnrolledAt
);
