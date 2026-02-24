namespace WpfApi1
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
}