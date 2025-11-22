using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Instructor
{
    public class InstructorUpdateDTO : InstructorAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
