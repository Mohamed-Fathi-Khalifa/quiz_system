using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Question
{
    public class QuestionAddDTO
    {
        [Required(ErrorMessage = "Question text is required")]
        public string? Text { get; set; }

        [Required(ErrorMessage = "Level is required")]
        public QuestionLevel? Level { get; set; }

        [Required(ErrorMessage = "Instructor ID is required")]
        public int? InstructorId { get; set; }
    }
}
