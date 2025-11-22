using quiz_system.DTOS.ExamQuestion;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IExamQuestionServices
    {
        Task<(ErrorCode, ExamQuestionGetDTO?)> AddQuestionToExamAsync(ExamQuestionAddDTO dto);
        Task<(ErrorCode, ExamQuestionGetDTO?)> UpdateQuestionOrderAsync(ExamQuestionUpdateDTO dto);
        Task<ErrorCode> RemoveQuestionFromExamAsync(int id);
        Task<(ErrorCode, ExamQuestionGetDTO?)> GetExamQuestionByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<ExamQuestionGetDTO>)> GetQuestionsByExamIdAsync(int examId);
    }
}
