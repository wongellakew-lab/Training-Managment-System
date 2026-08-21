using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("[Controller]")]

public class StudentController : ControllerBase
{
    private readonly IStudentService StudentService;
    public StudentController(IStudentService service)
    {
        StudentService = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllStudents()
    {
        var students = await StudentService.GetAllStudentsAsync();
        return Ok(students);
    }
}

