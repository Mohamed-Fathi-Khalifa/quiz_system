using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class ExamAssignmentRepository : GeneralRepository<ExamAssignment> ,IExamAssignmentRepository
{
    public ExamAssignmentRepository(ApplicationDbContext context) : base(context) { }
}
