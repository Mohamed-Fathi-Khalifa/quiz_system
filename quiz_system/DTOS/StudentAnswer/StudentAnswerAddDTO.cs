using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.StudentAnswer
{
    public class StudentAnswerAddDTO
    {
        [Required(ErrorMessage = "Exam Assignment ID is required")]
        public int? ExamAssignmentId { get; set; }

        [Required(ErrorMessage = "Question ID is required")]
        public int? QuestionId { get; set; }

        public int? ChoiceId { get; set; }

        public string? AnswerText { get; set; }

        [Range(0, 100)]
        public decimal? Score { get; set; } = 0;

        public DateTime? AnsweredAt { get; set; } = DateTime.Now;
    }
}
