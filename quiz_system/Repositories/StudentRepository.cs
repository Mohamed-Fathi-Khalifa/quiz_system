using Microsoft.EntityFrameworkCore;
using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;


public class StudentRepository : GeneralRepository<Student>,IStudentRepository
{
    public StudentRepository(ApplicationDbContext context) : base(context) { }
}
