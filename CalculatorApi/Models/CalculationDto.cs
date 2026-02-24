using System.ComponentModel.DataAnnotations;

namespace CalculatorApi.Models
{
    public class CreateCalculationDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Число A должно быть положительным")]
        public int A { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Число B должно быть положительным")]
        public int B { get; set; }
    }
}