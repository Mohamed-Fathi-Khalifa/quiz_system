using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class ExamRepository : GeneralRepository<Exam> , IExamRepository
{
    public ExamRepository(ApplicationDbContext context) : base(context) { }
}
