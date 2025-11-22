using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;
public class Course : BaseModel
{
    [Key]
    public int ID { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? InstructorId { get; set; }

    [ForeignKey("InstructorId")]
    public Instructor? Instructor { get; set; }
    public ICollection<Enrollment>? Enrollments { get; set; }
    public ICollection<Exam>? Exams { get; set; }
}
