using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Result
{
    public class ResultAddDTO
    {
        [Required(ErrorMessage = "Exam ID is required")]
        public int? ExamId { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "Exam Assignment ID is required")]
        public int? ExamAssignmentId { get; set; }

        [Required(ErrorMessage = "Total score is required")]
        [Range(0, 1000, ErrorMessage = "Score must be non-negative")]
        public decimal? TotalScore { get; set; }

        public DateTime? SubmittedAt { get; set; } = DateTime.Now;
    }
}
