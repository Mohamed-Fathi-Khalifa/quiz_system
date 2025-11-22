using quiz_system.DTOS.Course;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface ICourseServices
    {
        Task<(ErrorCode, CourseGetDTO?)> AddCourseAsync(CourseAddDTO dto);
        Task<(ErrorCode, CourseGetDTO?)> UpdateCourseAsync(CourseUpdateDTO dto);
        Task<ErrorCode> DeleteCourseAsync(int id);
        Task<(ErrorCode, CourseGetDTO?)> GetCourseByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<CourseGetDTO>)> GetAllCoursesAsync();
    }
}
