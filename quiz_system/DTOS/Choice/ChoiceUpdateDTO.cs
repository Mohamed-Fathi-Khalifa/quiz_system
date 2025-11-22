using System.ComponentModel.DataAnnotations;

namespace quiz_system.DTOS.Choice
{
    public class ChoiceUpdateDTO : ChoiceAddDTO
    {
        [Required]
        public int ID { get; set; }
    }
}
