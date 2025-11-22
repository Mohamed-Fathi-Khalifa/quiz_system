namespace quiz_system.DTOS.Student
{
    public class StudentGetDTO
    {
        public int ID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
