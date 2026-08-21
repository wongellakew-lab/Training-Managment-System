using System.Runtime.CompilerServices;
using MediatR;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Queries;

public class GetEnrollmentsHandler(IEnrollmentService enrollmentService) : IRequestHandler<GetEnrollmentsQuery, List<EnrollmentWithNameDto>>
{
    public async Task<List<EnrollmentWithNameDto>> Handle(GetEnrollmentsQuery query, CancellationToken ct)
    {
        var enrollments = await enrollmentService.GetEnrollmentsAsync(ct);

        return enrollments;
    }
}