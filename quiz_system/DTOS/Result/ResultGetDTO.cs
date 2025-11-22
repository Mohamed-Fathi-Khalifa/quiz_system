namespace quiz_system.DTOS.Result
{
    public class ResultGetDTO
    {
        public int ID { get; set; }
        public int? ExamId { get; set; }
        public int? StudentId { get; set; }
        public int? ExamAssignmentId { get; set; }
        public decimal? TotalScore { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
