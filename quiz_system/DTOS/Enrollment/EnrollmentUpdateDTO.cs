using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Enrollment
{
    public class EnrollmentUpdateDTO : EnrollmentAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
