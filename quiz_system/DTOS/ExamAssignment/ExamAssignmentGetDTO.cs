namespace quiz_system.DTOS.ExamAssignment
{
    public class ExamAssignmentGetDTO
    {
        public int ID { get; set; }
        public int? StudentId { get; set; }
        public int? ExamId { get; set; }
        public DateTime AssignmentDate { get; set; }
        public DateTime? DueDate { get; set; }
        public bool? IsTaken { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
