using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    [Table("FirePremiumCalculationResults")]
    public class FirePremiumCalculationResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResultId { get; set; } // 主キーは別に用意する

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int PolicyId { get; set; }
        public decimal CoverageAmount { get; set; }
        public decimal AnnualPremium { get; set; }

        public decimal PropertyFactor { get; set; }
        public decimal AreaFactor { get; set; }

        public decimal BaseRate { get; set; }
        public decimal BuildingFactor { get; set; }
        public decimal RiskZoneFactor { get; set; }
        public decimal TermFactor { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public DateTime CalculatedAt { get; set; }
    }
}
