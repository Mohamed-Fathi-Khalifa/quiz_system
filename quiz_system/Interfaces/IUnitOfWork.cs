using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quiz_system.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IChoiceRepository Choice { get; }
    ICourseRepository Course { get; }
    IEnrollmentRepository Enrollment { get; }
    IExamAssignmentRepository ExamAssignment { get; }
    IExamQuestionRepository ExamQuestion { get; }
    IInstructorRepository Instructor { get; }
    IQuestionRepository Question { get; }
    IResultRepository Result { get; }
    IStudentAnswerRepository StudentAnswer { get; }
    IStudentRepository Student { get; }
    IExamRepository Exam { get; }

    Task<int> SaveChangesAsync();
    public IDbContextTransaction BeginTransaction();
    public void Commit();

    public void Rollback();

}
