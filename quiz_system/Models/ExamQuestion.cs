using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class ExamQuestion : BaseModel
{
    [Key]
    public int ID { get; set; }
    public int? ExamId { get; set; }

    [ForeignKey("ExamId")]

    public Exam? Exam { get; set; }
    public int? QuestionId { get; set; }
    [ForeignKey("QuestionId")]

    public Question? Question { get; set; }
    public int? Order { get; set; }
}
