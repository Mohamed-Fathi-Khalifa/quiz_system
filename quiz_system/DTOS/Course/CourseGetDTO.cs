namespace quiz_system.DTOS.Course
{
    public class CourseGetDTO
    {
        public int ID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? InstructorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
