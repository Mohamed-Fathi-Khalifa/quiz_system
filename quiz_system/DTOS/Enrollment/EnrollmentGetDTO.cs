namespace quiz_system.DTOS.Enrollment
{
    public class EnrollmentGetDTO
    {
        public int ID { get; set; }
        public int? StudentId { get; set; }
        public int? CourseId { get; set; }
        public DateTime? EnrolledAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
