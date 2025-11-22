namespace quiz_system.DTOS.ExamQuestion
{
    public class ExamQuestionGetDTO
    {
        public int ID { get; set; }
        public int? ExamId { get; set; }
        public int? QuestionId { get; set; }
        public int? Order { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
