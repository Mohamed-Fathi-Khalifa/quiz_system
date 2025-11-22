namespace quiz_system.DTOS.Choice
{
    public class ChoiceGetDTO
    {
        public int ID { get; set; }
        public string? Text { get; set; }
        public bool IsCorrect { get; set; }
        public int? QuestionId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
