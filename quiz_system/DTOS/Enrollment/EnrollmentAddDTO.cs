using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Enrollment
{
    public class EnrollmentAddDTO
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "Course ID is required")]
        public int? CourseId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;
    }
}
