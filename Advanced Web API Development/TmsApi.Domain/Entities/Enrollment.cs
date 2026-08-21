using System;
using System.Text.Json.Serialization;

namespace TmsApi.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public decimal? Grade { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
    public bool IsArchived { get; set; }
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnrollmentStatus
{
    Pending, Approved, Rejected
};