using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class Enrollment : BaseModel
{
    [Key]
    public int ID { get; set; }
    public int? StudentId { get; set; }

    [ForeignKey("StudentId")]
    public Student? Student { get; set; }
    public int? CourseId { get; set; }

    [ForeignKey("CourseId")]
    public Course? Course { get; set; }
    public DateTime? EnrolledAt { get; set; }
}
