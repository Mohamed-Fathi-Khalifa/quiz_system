using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class StudentAnswer : BaseModel
{
    [Key]
    public int ID { get; set; }
    public int? ExamAssignmentId { get; set; }
    [ForeignKey("ExamAssignmentId")]

    public ExamAssignment? ExamAssignment { get; set; }
    public int? QuestionId { get; set; }
    [ForeignKey("QuestionId")]

    public Question? Question { get; set; }
    public int? ChoiceId { get; set; }
    [ForeignKey("ChoiceId")]

    public Choice? Choice { get; set; }
    public string? AnswerText { get; set; }
    public decimal? Score { get; set; }
    public DateTime? AnsweredAt { get; set; }
}
