using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Result
{
    public class ResultUpdateDTO
    {
        [Required]
        public int ID { get; set; }

        [Range(0, 1000, ErrorMessage = "Score must be non-negative")]
        public decimal? TotalScore { get; set; }

        public DateTime? SubmittedAt { get; set; }
    }
}
