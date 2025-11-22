using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.ExamQuestion
{
    public class ExamQuestionUpdateDTO
    {
        [Required]
        public int ID { get; set; }

        [Required]
        public int? Order { get; set; }
    }
}
