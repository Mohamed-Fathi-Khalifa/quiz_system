using System.ComponentModel.DataAnnotations;

namespace quiz_system.Models;

public class Student : BaseModel
{
    [Key]
    public int ID { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public ICollection<Enrollment>? Enrollments { get; set; }
    public ICollection<ExamAssignment>? ExamAssignments { get; set; }
    public ICollection<StudentAnswer>? StudentAnswers { get; set; }
    public ICollection<Result>? Results { get; set; }
}
