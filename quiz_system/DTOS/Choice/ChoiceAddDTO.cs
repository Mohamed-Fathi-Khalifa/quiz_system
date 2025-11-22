using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Choice
{
    public class ChoiceAddDTO
    {
        [Required(ErrorMessage = "Choice text is required")]
        public string? Text { get; set; }

        public bool IsCorrect { get; set; } = false; 

        [Required(ErrorMessage = "Question ID is required")]
        public int? QuestionId { get; set; }
    }
}
