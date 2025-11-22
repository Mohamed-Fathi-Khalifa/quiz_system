using quiz_system.DTOS.StudentAnswer;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IStudentAnswerServices
    {
        Task<(ErrorCode, StudentAnswerGetDTO?)> AddAnswerAsync(StudentAnswerAddDTO dto);
        Task<(ErrorCode, StudentAnswerGetDTO?)> UpdateAnswerAsync(StudentAnswerUpdateDTO dto);
        Task<ErrorCode> DeleteAnswerAsync(int id);
        Task<(ErrorCode, StudentAnswerGetDTO?)> GetAnswerByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<StudentAnswerGetDTO>)> GetAnswersByAssignmentIdAsync(int assignmentId);
    }
}
