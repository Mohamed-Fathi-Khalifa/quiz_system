using Microsoft.EntityFrameworkCore;
using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories
{
    public class InstructorRepository : GeneralRepository<Instructor>, IInstructorRepository
    {
       public InstructorRepository(ApplicationDbContext context) : base(context) { }
}
}
