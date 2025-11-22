using System.ComponentModel.DataAnnotations;

namespace quiz_system.Models;
public class Instructor : BaseModel
{
    [Key]
    public int ID { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public ICollection<Course>? Courses { get; set; }
    public ICollection<Question>? Questions { get; set; }
    public ICollection<Exam>? Exams { get; set; }
}