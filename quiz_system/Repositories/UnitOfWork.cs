
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using quiz_system.Data;
using quiz_system.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quiz_system.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction _transaction;

    public IChoiceRepository Choice { get; }
    public ICourseRepository Course { get; }
    public IEnrollmentRepository Enrollment { get; }
    public IExamAssignmentRepository ExamAssignment { get; }
    public IExamQuestionRepository ExamQuestion { get; }
    public IExamRepository Exam { get; }
    public IInstructorRepository Instructor { get; }
    public IQuestionRepository Question { get; }
    public IResultRepository Result { get; }
    public IStudentAnswerRepository StudentAnswer { get; }
    public IStudentRepository Student { get; }





    public UnitOfWork(
        ApplicationDbContext context,
        IChoiceRepository choiceRepository,
        ICourseRepository courseRepository,
        IEnrollmentRepository enrollmentRepository,
        IExamAssignmentRepository examAssignmentRepository,
        IExamQuestionRepository examQuestionRepository,
        IExamRepository examRepository,
        IInstructorRepository instructorRepository,
        IQuestionRepository questionRepository,
        IResultRepository resultRepository,
        IStudentAnswerRepository studentAnswerRepository,
        IStudentRepository studentRepository

    )
    {
        _context = context;
        Choice = choiceRepository;
        Course = courseRepository;
        Enrollment = enrollmentRepository;
        ExamAssignment = examAssignmentRepository;
        ExamQuestion = examQuestionRepository;
        Exam = examRepository;
        Instructor = instructorRepository;
        Question = questionRepository;
        Result = resultRepository;
        StudentAnswer = studentAnswerRepository;
        Student = studentRepository;

    }

    public async Task<int> SaveChangesAsync()
    {
        foreach (var entry in _context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Modified)
            {
                var updatedAtProperty = entry.Properties
                    .FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");

                if (updatedAtProperty is not null)
                    updatedAtProperty.CurrentValue = DateTime.UtcNow;
            }
        }

        return await _context.SaveChangesAsync();
    }
    public IDbContextTransaction BeginTransaction()
    {
       return _transaction = _context.Database.BeginTransaction();
    }

    public void Commit()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
    }

    public void Rollback()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}