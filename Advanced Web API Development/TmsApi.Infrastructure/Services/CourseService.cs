using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using Microsoft.Extensions.Logging;
using TmsApi.Application.Courses.Commands;

namespace TmsApi.Infrastructure.Services;

public class CourseService(TmsDbContext dbContext, ILogger<CourseService> logger) : ICourseService
{
    public async Task<List<Course>> GetAllCourseAsync(CancellationToken ct)
    {
        var list = await dbContext.Courses.ToListAsync(ct);
        return list;
    }
    public Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct) =>
        dbContext.Courses
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CourseResponseDto(
                    c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count
                ))
                .FirstOrDefaultAsync(ct);

    public Task<CourseResponseDto?> GetByCodeAsync(string code, CancellationToken ct) =>
    dbContext.Courses
              .AsNoTracking()
              .Where(c => c.Code == code)
              .Select(c => new CourseResponseDto(
                  c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count
              ))
              .FirstOrDefaultAsync(ct);
    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct)
    {
        IQueryable<Course> query = dbContext.Courses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(c => EF.Functions.ILike(c.Title, $"%{request.Search}%") || EF.Functions.ILike(c.Code, $"%{request.Search}%"));

        var totalcount = await query.CountAsync(ct);

        var SortedQuery = request.OrderBy switch
        {
            "Code" => request.Descending ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
            "MaxCapacity" => request.Descending ? query.OrderByDescending(c => c.MaxCapacity) : query.OrderBy(c => c.MaxCapacity),
            _ => request.Descending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title)
        };

        var items = await SortedQuery
                            .Skip((request.Page - 1) * request.PageSize)
                            .Take(request.PageSize)
                            .Select(c => new CourseResponseDto(
                                c.Id,
                                c.Code,
                                c.Title,
                                c.MaxCapacity,
                                c.Enrollments.Count
                            )).ToListAsync(ct);

        return new PagedResponse<CourseResponseDto>
        {
            Items = items,
            TotalCount = totalcount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
    public async Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity
        };
        dbContext.Courses.Add(course);
        await dbContext.SaveChangesAsync(ct);

        logger.LogInformation("Created course {CourseId} ({Code})", course.Id, course.Code);
        return (await GetByIdAsync(course.Id, ct))!;
    }
    public async Task UpdateAsync(CourseUpdateDto course, CancellationToken ct)
    {
        var Course = await dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == course.Id, ct);

        if (course is null)
        {
            throw new($"Course with ID {course.Id} not found");
        }

        Course.Id = course.Id;
        Course.Code = course.Code;
        Course.Title = course.Title;
        Course.MaxCapacity = course.MaxCapacity;

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<List<CourseResponseDto>> SearchByTitle(string term, CancellationToken ct)
    {
        IQueryable<Course> query = dbContext.Courses.AsNoTracking();
        if (string.IsNullOrWhiteSpace(term))
            return new List<CourseResponseDto>();

        query = query.Where(c => EF.Functions.ILike(c.Title, $"%{term}%"));
        var courses = await query.Select(c => new CourseResponseDto(
                            c.Id,
                            c.Code,
                            c.Title,
                            c.MaxCapacity,
                            c.Enrollments.Count
                        )).ToListAsync(ct);
        return courses;
    }
    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        dbContext.Courses.AsNoTracking().AnyAsync(c => c.Code == code);
}
