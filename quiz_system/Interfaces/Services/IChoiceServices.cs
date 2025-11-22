using quiz_system.DTOS.Choice;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IChoiceServices
    {
        Task<(ErrorCode, ChoiceGetDTO?)> AddChoiceAsync(ChoiceAddDTO dto);
        Task<(ErrorCode, ChoiceGetDTO?)> UpdateChoiceAsync(ChoiceUpdateDTO dto);
        Task<ErrorCode> DeleteChoiceAsync(int id);
        Task<(ErrorCode, ChoiceGetDTO?)> GetChoiceByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<ChoiceGetDTO>)> GetAllChoicesAsync();
        Task<(ErrorCode, IEnumerable<ChoiceGetDTO>)> GetChoicesByQuestionIdAsync(int questionId);
    }
}
