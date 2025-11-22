using quiz_system.DTOS.Enrollment;
using quiz_system.Models.Enums;

namespace quiz_system.Interfaces.Services
{
    public interface IEnrollmentServices
    {
        Task<(ErrorCode, EnrollmentGetDTO?)> AddEnrollmentAsync(EnrollmentAddDTO dto);
        Task<(ErrorCode, EnrollmentGetDTO?)> UpdateEnrollmentAsync(EnrollmentUpdateDTO dto);
        Task<ErrorCode> DeleteEnrollmentAsync(int id);
        Task<(ErrorCode, EnrollmentGetDTO?)> GetEnrollmentByIdAsync(int id);
        Task<(ErrorCode, IEnumerable<EnrollmentGetDTO>)> GetAllEnrollmentsAsync();
        Task<(ErrorCode, IEnumerable<EnrollmentGetDTO>)> GetEnrollmentsByStudentIdAsync(int studentId);
    }
}
