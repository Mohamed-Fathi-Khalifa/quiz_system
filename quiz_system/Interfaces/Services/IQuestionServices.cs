using quiz_system.DTOS.Question;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IQuestionServices
    {
        Task<(ErrorCode, QuestionGetDTO?)> AddQuestionAsync(QuestionAddDTO dto);
        Task<(ErrorCode, QuestionGetDTO?)> UpdateQuestionAsync(QuestionUpdateDTO dto);
        Task<ErrorCode> DeleteQuestionAsync(int id);
        Task<(ErrorCode, QuestionGetDTO?)> GetQuestionByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetAllQuestionsAsync();
        Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetQuestionsByInstructorIdAsync(int instructorId);
        Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetQuestionsByLevelAsync(QuestionLevel level);
    }
}
