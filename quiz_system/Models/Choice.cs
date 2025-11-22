using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quiz_system.Models;

public class Choice : BaseModel
{
    [Key]
    public int ID { get; set; }
    public string? Text { get; set; }
    public bool? IsCorrect { get; set; }
    public int? QuestionId { get; set; }

    [ForeignKey("QuestionId")]

    public Question? Question { get; set; }
    public ICollection<StudentAnswer>? StudentAnswers { get; set; }
}
