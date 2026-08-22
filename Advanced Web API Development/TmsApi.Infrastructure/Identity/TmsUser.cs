using Microsoft.AspNetCore.Identity;
using TmsApi.Domain.Entities;

namespace TmsApi.Infrastructure.Identity;

public class TmsUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Department { get; set; }

    public Student? Student { get; set; }
    public Instructor? Instructor { get; set; }
}

