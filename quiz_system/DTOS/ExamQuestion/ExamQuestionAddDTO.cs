using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.ExamQuestion
{
    public class ExamQuestionAddDTO
    {
        [Required(ErrorMessage = "Exam ID is required")]
        public int? ExamId { get; set; }

        [Required(ErrorMessage = "Question ID is required")]
        public int? QuestionId { get; set; }

        public int? Order { get; set; }
    }
}
