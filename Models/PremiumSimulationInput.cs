namespace InsuranceProductManager2.Models
{
    public class PremiumSimulationInput
    {
        public int CustomerId { get; set; }
        public decimal CoverageAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Gender { get; set; } = "";
    }
}