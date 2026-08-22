namespace TmsApi.Domain.Entities;

public class Instructor
{
    public int Id { get; set; }
    public required string EmployeeNumber { get; set; }
    public required string Name { get; set; }
    public string? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public string? UserId { get; set; }
}
