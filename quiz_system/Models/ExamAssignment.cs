// File Path: Models/ExamAssignment.cs (بعد التعديل)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class ExamAssignment : BaseModel
{
    [Key]
    public int ID { get; set; }
    public int? ExamId { get; set; }
    [ForeignKey("ExamId")]
    public Exam? Exam { get; set; }
    public int? StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student? Student { get; set; }
    public DateTime? AssignedAt { get; set; }

    public DateTime? DueDate { get; set; }
    public bool? IsTaken { get; set; }      
    public bool? IsCompleted { get; set; }  
    public DateTime? CompletedAt { get; set; } 

    public ICollection<StudentAnswer>? StudentAnswers { get; set; }
    public Result? Result { get; set; }
}