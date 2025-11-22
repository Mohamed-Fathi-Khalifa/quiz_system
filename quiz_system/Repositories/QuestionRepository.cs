using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class QuestionRepository : GeneralRepository<Question> , IQuestionRepository
{
    public QuestionRepository(ApplicationDbContext context) : base(context) { }
}
