using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Student
{
    public class StudentUpdateDTO : StudentAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
