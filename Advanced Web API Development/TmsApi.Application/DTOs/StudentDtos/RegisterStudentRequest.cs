using System.ComponentModel.DataAnnotations;

namespace TmsApi.Application.DTOs;

public record RegisterStudentRequest
{
    [Required, RegularExpression(@"^TMS-[0-9]{4}-[0-9]{4}$",
            ErrorMessage = "Registration Number must follow the pattern TMS-0000-0000 (e.g., TMS-2026-0001).")]
    public required string RegistrationNumber { get; init; }

    [Required, MaxLength(200)]
    public required string Name { get; init; }

    public decimal GPA { get; init; }
    public bool IsActive { get; init; }
}