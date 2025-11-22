using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.ExamAssignment
{
    public class ExamAssignmentAddDTO
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "Exam ID is required")]
        public int? ExamId { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime AssignmentDate { get; set; } = DateTime.Now;
    }
}
