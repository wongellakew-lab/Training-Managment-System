using AutoMapper;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Mappers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentResponseDto>();
        CreateMap<Course, CourseResponseDto>();
        CreateMap<Enrollment, EnrollmentResponseDtos>();

    }
}