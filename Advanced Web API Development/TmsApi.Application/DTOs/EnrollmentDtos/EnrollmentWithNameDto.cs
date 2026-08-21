using TmsApi.Domain.Entities;

namespace TmsApi.Application.DTOs;

public record EnrollmentWithNameDto(

    int Id,
    int CourseId,
    int StudentId,
    string StudentName,
    string CourseName,
    EnrollmentStatus Status,
    DateTime EnrolledAt
  );
