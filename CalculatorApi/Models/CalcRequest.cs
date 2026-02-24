namespace CalculatorApi.Models
{
    public class CalcRequest
    {
        public int A { get; set; }
        public int B { get; set; }
    }

    public class Calculation
    {
        public int Id { get; set; }
        
        public int A { get; set; }
        public int B { get; set; }
        public int Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class CalculationDto
    {
        public int A { get; set; }
        public int B { get; set; }
        public int Result { get; set; }
        public string Operation { get; set; } = "Умножение"; 
    }
}