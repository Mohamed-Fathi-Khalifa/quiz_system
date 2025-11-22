using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Exam
{
    public class ExamUpdateDTO : ExamAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
