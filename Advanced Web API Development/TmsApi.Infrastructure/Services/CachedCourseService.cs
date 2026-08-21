using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Caching;
namespace TmsApi.Infrastructure.Services;

public class CachedCourseService(
HybridCache cache,
ICourseService service,
ILogger<CachedCourseService> logger)
: ICachedCourseService
{
    public async Task<CourseResponseDto> GetCourseAsync(string code, CancellationToken ct)
    {
        var key = CacheKeys.Course(code);
        var dbHit = false;
        var dto = await cache.GetOrCreateAsync(
        key,
        (service, code),
        async (state, token) =>
        {
            dbHit = true;
            var course = await state.service.GetByCodeAsync(state.code, token)
            ?? throw new KeyNotFoundException($"Course {state.code} not found.");

            return new CourseResponseDto(
            course.Id, course.Title, course.Code,
            course.MaxCapacity, course.EnrollmentCount);
        },
        tags: [CacheKeys.CoursesTag],
        cancellationToken: ct);
        if (!dbHit)
            logger.LogInformation("Cache HIT for {Key}", key);
        else
            logger.LogInformation("Cache MISS for {Key} fetching from DB", key);
        if (dbHit)
            TmsMeters.CacheMisses.Add(1, new KeyValuePair<string, object?>("key.kind",
           "course"));
        else
            TmsMeters.CacheHits.Add(1, new KeyValuePair<string, object?>("key.kind",
           "course"));

        return dto;
    }
    public async Task<List<CourseResponseDto>> GetAllCoursesAsync(CancellationToken ct)
    {
        var key = CacheKeys.CoursesAll;
        var dbHit = false;
        var list = await cache.GetOrCreateAsync(
        key,
        service,
        async (state, token) =>
        {
            dbHit = true;
            var courses = await state.GetAllCourseAsync(token);
            return courses.Select(c => new CourseResponseDto(
                        c.Id, c.Title, c.Code,
                        c.MaxCapacity, c.Enrollments.Count)).ToList();
        },
        tags: [CacheKeys.CoursesTag],
        cancellationToken: ct);
        if (!dbHit)
            logger.LogInformation("Cache HIT for {Key}", key);
        else
            logger.LogInformation("Cache MISS for {Key} fetching from DB", key);
        if (dbHit)
            TmsMeters.CacheMisses.Add(1, new KeyValuePair<string, object?>("key.kind",
           "course"));
        else
            TmsMeters.CacheHits.Add(1, new KeyValuePair<string, object?>("key.kind",
           "course"));
        return list;
    }
    public async Task InvalidateCourseCacheAsync(CancellationToken ct)
    {
        logger.LogInformation("Invalidating cache tag {Tag}", CacheKeys.CoursesTag);
        await cache.RemoveByTagAsync(CacheKeys.CoursesTag, ct);
    }
}