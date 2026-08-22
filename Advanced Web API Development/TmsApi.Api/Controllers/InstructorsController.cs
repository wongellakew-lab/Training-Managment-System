using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Route("[controller]")]
public class InstructorsController : ControllerBase
{
    private readonly TmsDbContext _dbContext;

    public InstructorsController(TmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllInstructors()
    {
        var instructors = await _dbContext.Instructors.AsNoTracking().ToListAsync();
        return Ok(instructors);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentInstructor()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { detail = "User is not authenticated." });
        }

        var instructor = await _dbContext.Instructors
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.UserId == userId);

        if (instructor == null)
        {
            return NotFound(new { detail = "Instructor record not found for the authenticated user." });
        }

        return Ok(instructor);
    }
}
