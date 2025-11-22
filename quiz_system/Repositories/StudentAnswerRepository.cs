using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories
{
    public class StudentAnswerRepository : GeneralRepository<StudentAnswer> , IStudentAnswerRepository
    {
        public StudentAnswerRepository(ApplicationDbContext context) : base(context) { }
    }
}
