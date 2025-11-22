using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Instructor
{
    public class InstructorAddDTO
    {
        [Required]
        public string? FullName { get; set; }
        [Required, EmailAddress]
        public string? Email { get; set; }
    }
}
