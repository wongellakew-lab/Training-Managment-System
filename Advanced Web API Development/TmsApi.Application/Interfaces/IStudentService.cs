using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface IStudentService
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByUserIdAsync(string userId);
}