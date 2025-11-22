using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.ExamAssignment
{
    public class ExamAssignmentUpdateDTO
    {
        [Required]
        public int ID { get; set; }

        public DateTime? DueDate { get; set; }

        public bool? IsTaken { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
