using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class ExamQuestionRepository : GeneralRepository<ExamQuestion> , IExamQuestionRepository
{
    public ExamQuestionRepository(ApplicationDbContext context) : base(context) { }
}
