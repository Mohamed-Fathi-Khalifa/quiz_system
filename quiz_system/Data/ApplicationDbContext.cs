using Microsoft.EntityFrameworkCore;
using quiz_system.Models;
using System.Diagnostics;

namespace quiz_system.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{

    //        optionsBuilder.UseSqlServer(@"Server=.;Database=quiz_system;Trusted_Connection=True;Encrypt=False;")
    //                      .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
    //                      .LogTo(log => Debug.WriteLine(log), LogLevel.Information)
    //                      .EnableSensitiveDataLogging(true);
    //}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);



        modelBuilder.Entity<Instructor>().HasData(
            new Instructor {ID = 1, FullName = "Dr. Ahmed Nabil", Email = "ahmed.nabil@univ.edu" },
            new Instructor {ID = 2, FullName = "Dr. Sara Ali", Email = "sara.ali@univ.edu" },
            new Instructor {ID = 3, FullName = "Dr. Mahmoud Adel", Email = "mahmoud.adel@univ.edu" },
            new Instructor {ID = 4, FullName = "Dr. Mona Hassan", Email = "mona.hassan@univ.edu" },
            new Instructor {ID = 5, FullName = "Dr. Tamer Fathi", Email = "tamer.fathi@univ.edu" }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student {ID= 1, FullName = "Mohamed Fathi", Email = "mohamed.fathi@student.com" },
            new Student {ID = 2, FullName = "Ali Hassan", Email = "ali.hassan@student.com" },
            new Student {ID = 3, FullName = "Noura Adel", Email = "noura.adel@student.com" },
            new Student {ID = 4, FullName = "Mina Samir", Email = "mina.samir@student.com" },
            new Student {ID = 5, FullName = "Rana Khaled", Email = "rana.khaled@student.com" }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { ID = 1, Title = "C# Programming", Description = "Introduction to C# and OOP", InstructorId = 1 },
            new Course { ID = 2, Title = "ASP.NET Core", Description = "Building web applications with .NET", InstructorId = 2 },
            new Course { ID = 3, Title = "Entity Framework Core", Description = "Database access using EF Core", InstructorId = 3 },
            new Course { ID = 4, Title = "Web API Development", Description = "Create and consume REST APIs", InstructorId = 4 },
            new Course { ID = 5, Title = "SQL Server", Description = "Database design and queries", InstructorId = 5 }
        );

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { ID = 1, StudentId = 1, CourseId = 1, EnrolledAt = DateTime.Now.AddDays(-20) },
            new Enrollment { ID = 2, StudentId = 2, CourseId = 2, EnrolledAt = DateTime.Now.AddDays(-18) },
            new Enrollment { ID = 3, StudentId = 3, CourseId = 3, EnrolledAt = DateTime.Now.AddDays(-15) },
            new Enrollment { ID = 4, StudentId = 4, CourseId = 4, EnrolledAt = DateTime.Now.AddDays(-10) },
            new Enrollment { ID = 5, StudentId = 5, CourseId = 5, EnrolledAt = DateTime.Now.AddDays(-5) }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question { ID = 1, Text = "What is C#?", Level = QuestionLevel.Simple, InstructorId = 1 },
            new Question { ID = 2, Text = "Explain MVC pattern in ASP.NET Core.", Level = QuestionLevel.Medium, InstructorId = 2 },
            new Question { ID = 3, Text = "What is the role of DbContext in EF Core?", Level = QuestionLevel.Medium, InstructorId = 3 },
            new Question { ID = 4, Text = "What is the difference between REST and SOAP?", Level = QuestionLevel.Hard, InstructorId = 4 },
            new Question { ID = 5, Text = "What is a primary key in SQL?", Level = QuestionLevel.Simple, InstructorId = 5 }
        );

        modelBuilder.Entity<Choice>().HasData(
            new Choice { ID = 1, Text = "Programming Language", IsCorrect = true, QuestionId = 1 },
            new Choice { ID = 2, Text = "Database System", IsCorrect = false, QuestionId = 1 },
            new Choice { ID = 3, Text = "Architectural Pattern", IsCorrect = true, QuestionId = 2 },
            new Choice { ID = 4, Text = "Design Tool", IsCorrect = false, QuestionId = 2 },
            new Choice { ID = 5, Text = "Manages database access", IsCorrect = true, QuestionId = 3 }
        );

        modelBuilder.Entity<Exam>().HasData(
            new Exam { ID = 1, Title = "C# Basics Quiz", Type = ExamType.Quiz, CourseId = 1, NumberOfQuestions = 3 },
            new Exam { ID = 2, Title = "ASP.NET Core Mid Exam", Type = ExamType.Quiz, CourseId = 2, NumberOfQuestions = 4 },
            new Exam { ID = 3, Title = "EF Core Final", Type = ExamType.Final, CourseId = 3, NumberOfQuestions = 5 },
            new Exam { ID = 4, Title = "Web API Final", Type = ExamType.Final, CourseId = 4, NumberOfQuestions = 5 },
            new Exam { ID = 5, Title = "SQL Basics Quiz", Type = ExamType.Quiz, CourseId = 5, NumberOfQuestions = 3 }
        );

        modelBuilder.Entity<ExamQuestion>().HasData(
            new ExamQuestion { ID = 1, ExamId = 1, QuestionId = 1, Order = 1 },
            new ExamQuestion { ID = 2, ExamId = 2, QuestionId = 2, Order = 1 },
            new ExamQuestion { ID = 3, ExamId = 3, QuestionId = 3, Order = 1 },
            new ExamQuestion { ID = 4, ExamId = 4, QuestionId = 4, Order = 1 },
            new ExamQuestion { ID = 5, ExamId = 5, QuestionId = 5, Order = 1 }
        );

        modelBuilder.Entity<ExamAssignment>().HasData(
            new ExamAssignment { ID = 1, ExamId = 1, StudentId = 1, AssignedAt = DateTime.Now.AddDays(-3) },
            new ExamAssignment { ID = 2, ExamId = 2, StudentId = 2, AssignedAt = DateTime.Now.AddDays(-3) },
            new ExamAssignment { ID = 3, ExamId = 3, StudentId = 3, AssignedAt = DateTime.Now.AddDays(-3) },
            new ExamAssignment { ID = 4, ExamId = 4, StudentId = 4, AssignedAt = DateTime.Now.AddDays(-3) },
            new ExamAssignment { ID = 5, ExamId = 5, StudentId = 5, AssignedAt = DateTime.Now.AddDays(-3) }
        );

        modelBuilder.Entity<StudentAnswer>().HasData(
            new StudentAnswer { ID = 1, ExamAssignmentId = 1, QuestionId = 1, ChoiceId = 1, AnswerText = "C# is a programming language", Score = 1, AnsweredAt = DateTime.Now.AddDays(-2) },
            new StudentAnswer { ID = 2, ExamAssignmentId = 2, QuestionId = 2, ChoiceId = 3, AnswerText = "MVC separates logic, UI, and data", Score = 1, AnsweredAt = DateTime.Now.AddDays(-2) },
            new StudentAnswer { ID = 3, ExamAssignmentId = 3, QuestionId = 3, ChoiceId = 5, AnswerText = "DbContext is used for database access", Score = 1, AnsweredAt = DateTime.Now.AddDays(-2) },
            new StudentAnswer { ID = 4, ExamAssignmentId = 4, QuestionId = 4, ChoiceId = null, AnswerText = "REST uses HTTP and JSON", Score = 0.8m, AnsweredAt = DateTime.Now.AddDays(-2) },
            new StudentAnswer { ID = 5, ExamAssignmentId = 5, QuestionId = 5, ChoiceId = null, AnswerText = "Primary key uniquely identifies a record", Score = 1, AnsweredAt = DateTime.Now.AddDays(-2) }
        );

        modelBuilder.Entity<Result>().HasData(
            new Result { ID = 1, ExamId = 1, StudentId = 1, TotalScore = 100, SubmittedAt = DateTime.Now.AddDays(-1) },
            new Result { ID = 2, ExamId = 2, StudentId = 2, TotalScore = 90, SubmittedAt = DateTime.Now.AddDays(-1) },
            new Result { ID = 3, ExamId = 3, StudentId = 3, TotalScore = 80, SubmittedAt = DateTime.Now.AddDays(-1) },
            new Result { ID = 4, ExamId = 4, StudentId = 4, TotalScore = 85, SubmittedAt = DateTime.Now.AddDays(-1) },
            new Result { ID = 5, ExamId = 5, StudentId = 5, TotalScore = 95, SubmittedAt = DateTime.Now.AddDays(-1) }
        );



    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Choice> Choices { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<ExamQuestion> ExamQuestions { get; set; }
    public DbSet<ExamAssignment> ExamAssignments { get; set; }
    public DbSet<StudentAnswer> StudentAnswers { get; set; }
    public DbSet<Result> Results { get; set; }
    public DbSet<Instructor> Instructors { get; set; }

}
