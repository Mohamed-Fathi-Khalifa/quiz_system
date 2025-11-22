namespace quiz_system.DTOS.StudentAnswer
{
    public class StudentAnswerGetDTO
    {
        public int ID { get; set; }
        public int? ExamAssignmentId { get; set; }
        public int? QuestionId { get; set; }
        public int? ChoiceId { get; set; }
        public string? AnswerText { get; set; }
        public decimal? Score { get; set; }
        public DateTime? AnsweredAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
