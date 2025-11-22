using quiz_system.DTOS.Instructor;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IInstructorServices
    {
        Task<(ErrorCode, InstructorGetDTO?)> AddInstructorAsync(InstructorAddDTO dto);
        Task<(ErrorCode, InstructorGetDTO?)> UpdateInstructorAsync(InstructorUpdateDTO dto);
        Task<ErrorCode> DeleteInstructorAsync(int id);
        Task<(ErrorCode, InstructorGetDTO?)> GetInstructorByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<InstructorGetDTO>)> GetAllInstructorsAsync();
    }
}
