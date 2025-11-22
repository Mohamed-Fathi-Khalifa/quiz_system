using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.StudentAnswer
{
    public class StudentAnswerUpdateDTO
    {
        [Required]
        public int ID { get; set; }

        public int? ChoiceId { get; set; }
        public string? AnswerText { get; set; }

        [Range(0, 100)]
        public decimal? Score { get; set; }
    }
}
