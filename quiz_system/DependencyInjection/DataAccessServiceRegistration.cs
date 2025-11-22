using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Repositories;
using quiz_system.Services;
using quiz_system.Services.Implementation;
using System.Diagnostics;

namespace quiz_system.DependencyInjection;

public static class DataAccessServiceRegistration
{
    public static IServiceCollection AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. DbContext Registration
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("CS"))
           .LogTo(log => Debug.WriteLine(log), LogLevel.Information)
           .EnableSensitiveDataLogging(true));

        // 2. Repositories (Base & Custom)
        services.AddScoped(typeof(IGeneralRepository<>), typeof(GeneralRepository<>));

        services.AddScoped<IInstructorRepository, InstructorRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IExamRepository, ExamRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IChoiceRepository, ChoiceRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<IExamAssignmentRepository, ExamAssignmentRepository>();
        services.AddScoped<IStudentAnswerRepository, StudentAnswerRepository>();
        services.AddScoped<IExamQuestionRepository, ExamQuestionRepository>();
        services.AddScoped<IResultRepository, ResultRepository>();

        // 3. UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // 4. Services
        services.AddScoped<IStudentServices, StudentServices>();
        services.AddScoped<IInstructorServices, InstructorServices>();
        services.AddScoped<ICourseServices, CourseServices>();
        services.AddScoped<IExamServices, ExamServices>();
        services.AddScoped<IQuestionServices, QuestionServices>();
        services.AddScoped<IChoiceServices, ChoiceServices>();
        services.AddScoped<IEnrollmentServices, EnrollmentServices>();
        services.AddScoped<IExamAssignmentServices, ExamAssignmentServices>();
        services.AddScoped<IStudentAnswerServices, StudentAnswerServices>();
        services.AddScoped<IResultServices, ResultServices>();

        return services;
    }
}