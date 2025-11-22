using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Question
{
    public class QuestionUpdateDTO : QuestionAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
