using System;

namespace InsuranceProductManager2.Models
{
    public class FirePremiumSimulationInput
    {
        public int CustomerId { get; set; }
        public decimal CoverageAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? BuildingType { get; set; }
        public string? RiskZone { get; set; }
    }
}