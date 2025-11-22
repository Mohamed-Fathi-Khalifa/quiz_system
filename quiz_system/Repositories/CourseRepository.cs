using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class CourseRepository : GeneralRepository<Course> , ICourseRepository 
{
    public CourseRepository(ApplicationDbContext context) : base(context) {

    }
}
