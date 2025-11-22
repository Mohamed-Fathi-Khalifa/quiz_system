using quiz_system.DTOS.Student;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IStudentServices
    {
        Task<(ErrorCode, StudentGetDTO?)> AddStudentAsync(StudentAddDTO dto);
        Task<(ErrorCode, StudentGetDTO?)> UpdateStudentAsync(StudentUpdateDTO dto);
        Task<ErrorCode> DeleteStudentAsync(int id);
        Task<(ErrorCode, StudentGetDTO?)> GetStudentByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<StudentGetDTO>)> GetAllStudentsAsync();
    }
}
