using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class Question : BaseModel
{
    [Key]
    public int ID { get; set; }
    public string? Text { get; set; }
    public QuestionLevel? Level { get; set; }
    public int? InstructorId { get; set; }

    [ForeignKey("InstructorId")]
    public Instructor? Instructor { get; set; }
    public ICollection<Choice>? Choices { get; set; }
    public ICollection<ExamQuestion>? ExamQuestions { get; set; }
    public ICollection<StudentAnswer>? StudentAnswers { get; set; }
}

public enum QuestionLevel
{
    Simple = 0,
    Medium = 1,
    Hard = 2
}