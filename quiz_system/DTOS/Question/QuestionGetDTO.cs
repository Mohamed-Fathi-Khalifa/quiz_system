namespace quiz_system.DTOS.Question
{
    public class QuestionGetDTO
    {
        public int ID { get; set; }
        public string? Text { get; set; }
        public QuestionLevel? Level { get; set; }
        public int? InstructorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
