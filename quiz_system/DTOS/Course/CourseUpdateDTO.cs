using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Course
{
    public class CourseUpdateDTO : CourseAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
