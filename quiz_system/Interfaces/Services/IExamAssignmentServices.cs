using quiz_system.DTOS.ExamAssignment;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IExamAssignmentServices
    {
        Task<(ErrorCode, ExamAssignmentGetDTO?)> AddExamAssignmentAsync(ExamAssignmentAddDTO dto);
        Task<(ErrorCode, ExamAssignmentGetDTO?)> UpdateExamAssignmentAsync(ExamAssignmentUpdateDTO dto);
        Task<ErrorCode> DeleteExamAssignmentAsync(int id);
        Task<(ErrorCode, ExamAssignmentGetDTO?)> GetExamAssignmentByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAllExamAssignmentsAsync();
        Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAssignmentsByStudentIdAsync(int studentId);
        Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAssignmentsByExamIdAsync(int examId);
    }
}

