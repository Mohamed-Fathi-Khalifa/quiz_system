using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class EnrollmentRepository : GeneralRepository<Enrollment> , IEnrollmentRepository
{
    public EnrollmentRepository(ApplicationDbContext context) : base(context) { 
    
    }
}
