using NSubstitute;
using TmsApi.Application.Common;
using TmsApi.Application.DTOs;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using Xunit;

namespace TmsApi.Tests;

public class EnrollStudentHandlerTests
{
    [Fact]
    public async Task Handle_WhenAlreadyEnrolled_ReturnsDuplicateError()
    {
        // Arrange: create mock interfaces (Application-layer interfaces)
        var enrollmentService = Substitute.For<IEnrollmentService>();
        var courseService = Substitute.For<ICachedCourseService>();

        var course = new CourseResponseDto(1, "CS-401", "Advanced Web Dev", 30, 0);

        courseService
            .GetCourseAsync("CS-401", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(course));

        enrollmentService
            .ExistsAsync(99, "CS-401", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));

        var handler = new EnrollStudentHandler(enrollmentService, courseService);
        var command = new EnrollStudentCommand(StudentId: 99, CourseCode: "CS-401");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert: handler surfaces the duplicate without touching the database.
        Assert.False(result.IsSuccess);
        Assert.Equal("already_enrolled", result.Error.Code);
        Assert.Equal(EnrollmentError.AlreadyEnrolled(99, "CS-401"), result.Error);

        // The duplicate branch never writes — prove it.
        await enrollmentService
            .DidNotReceive()
            .AddAsync(Arg.Any<Enrollment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenCourseFull_ReturnsCapacityError()
    {
        // Arrange: course is at capacity (EnrollmentCount >= MaxCapacity).
        var enrollmentService = Substitute.For<IEnrollmentService>();
        var courseService = Substitute.For<ICachedCourseService>();

        var course = new CourseResponseDto(1, "CS-401", "Advanced Web Dev", 35, 35);

        courseService
            .GetCourseAsync("CS-401", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(course));

        var handler = new EnrollStudentHandler(enrollmentService, courseService);
        var command = new EnrollStudentCommand(StudentId: 100, CourseCode: "CS-401");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert: typed error matches the M7 sealed-record factory
        Assert.False(result.IsSuccess);
        Assert.Equal("course_full", result.Error.Code);
        Assert.Equal(EnrollmentError.CourseFull("Advanced Web Dev", 35), result.Error);

        await enrollmentService
            .DidNotReceive()
            .AddAsync(Arg.Any<Enrollment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SuccessfulPath_AddsEnrollmentOnce()
    {
        // Arrange: course has room, student is not already enrolled; expect one AddAsync call.
        var enrollmentService = Substitute.For<IEnrollmentService>();
        var courseService = Substitute.For<ICachedCourseService>();

        var course = new CourseResponseDto(1, "CS-401", "Advanced Web Dev", 35, 20);

        courseService
            .GetCourseAsync("CS-401", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(course));

        enrollmentService
            .ExistsAsync(100, "CS-401", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(false));

        var handler = new EnrollStudentHandler(enrollmentService, courseService);
        var command = new EnrollStudentCommand(StudentId: 100, CourseCode: "CS-401");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert: handler produced a typed success payload with the right IDs
        Assert.True(result.IsSuccess);
        Assert.Equal(100, result.Value.StudentId);
        Assert.Equal("CS-401", result.Value.CourseCode);

        // The interaction: AddAsync called exactly once with a row that points at the student and course
        await enrollmentService
            .Received(1)
            .AddAsync(
                Arg.Is<Enrollment>(e => e.StudentId == 100 && e.CourseId == 1),
                Arg.Any<CancellationToken>());
    }
}
