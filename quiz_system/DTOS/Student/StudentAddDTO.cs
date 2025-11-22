using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Student
{
    public class StudentAddDTO
    {
        [Required]
        public string? FullName { get; set; }
        [Required, EmailAddress]
        public string? Email { get; set; }
    }
}
