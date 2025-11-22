using quiz_system.DTOS.Result;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IResultServices
    {
        Task<(ErrorCode, ResultGetDTO?)> AddResultAsync(ResultAddDTO dto);
        Task<(ErrorCode, ResultGetDTO?)> UpdateResultAsync(ResultUpdateDTO dto);
        Task<ErrorCode> DeleteResultAsync(int id);
        Task<(ErrorCode, ResultGetDTO?)> GetResultByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetAllResultsAsync();
        Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetResultsByStudentIdAsync(int studentId);
        Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetResultsByExamIdAsync(int examId);
    }
}
