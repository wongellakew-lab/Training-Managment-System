using System.Text.Json.Serialization;

namespace TmsApi.Application.DTOs;

public record GradePayloadDto(
    [property: JsonPropertyName("studentId")] int StudentId,
    [property: JsonPropertyName("courseId")] int CourseId,
    [property: JsonPropertyName("score")] decimal Score
);

public record GradeResponseDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("success")] bool Success
);
