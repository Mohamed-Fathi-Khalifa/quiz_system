using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Course
{
    public class CourseAddDTO
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Instructor ID is required")]
        public int? InstructorId { get; set; }
    }
}
