using System.Collections.Immutable;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;

namespace TmsApi.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly TmsDbContext dbContext;
    public StudentService(TmsDbContext context)
    {
        dbContext = context;
    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        var list = await dbContext.Students.ToListAsync();
        return list;
    }

    public async Task<Student?> GetStudentByUserIdAsync(string userId)
    {
        return await dbContext.Students
            .Include(s => s.Enrollments)
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }
}