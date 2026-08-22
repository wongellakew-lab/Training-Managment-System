using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Route("[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService service)
    {
        _studentService = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllStudents()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return Ok(students);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentStudent()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { detail = "User is not authenticated." });
        }

        var student = await _studentService.GetStudentByUserIdAsync(userId);
        if (student == null)
        {
            return NotFound(new { detail = "Student record not found for the authenticated user." });
        }

        return Ok(student);
    }
}

