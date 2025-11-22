using quiz_system.DTOS.Exam;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IExamServices
    {
        Task<(ErrorCode, ExamGetDTO?)> AddExamAsync(ExamAddDTO dto);
        Task<(ErrorCode, ExamGetDTO?)> UpdateExamAsync(ExamUpdateDTO dto);
        Task<ErrorCode> DeleteExamAsync(int id);
        Task<(ErrorCode, ExamGetDTO?)> GetExamByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<ExamGetDTO>)> GetAllExamsAsync();
        Task<(ErrorCode, IEnumerable<ExamGetDTO>)> GetExamsByCourseIdAsync(int courseId);
    }
}
