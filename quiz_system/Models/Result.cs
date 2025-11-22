using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class Result : BaseModel
{
    [Key]
    public int ID { get; set; }
    public int? ExamId { get; set; }
    [ForeignKey("ExamId")]

    public Exam? Exam { get; set; }
    public int? StudentId { get; set; }
    [ForeignKey("StudentId")]

    public Student? Student { get; set; }
    public int? ExamAssignmentId { get; set; }
    [ForeignKey("ExamAssignmentId")]

    public ExamAssignment? ExamAssignment { get; set; }
    public decimal? TotalScore { get; set; }
    public DateTime? SubmittedAt { get; set; }
}
