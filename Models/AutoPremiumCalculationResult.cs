using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    [Table("AutoPremiumCalculationResults")]
    public class AutoPremiumCalculationResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResultId { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public decimal CoverageAmount { get; set; }
        public decimal AnnualPremium { get; set; }

        public decimal BaseRate { get; set; }
        public decimal VehicleFactor { get; set; } // 車種補正率
        public decimal AgeFactor { get; set; } // 内部用年齢補正率
        public decimal DriverAgeFactor { get; set; } // View 用年齢補正率
        public decimal AutoAgeFactor { get; set; } // 車齢補正率
        public decimal UsageFactor { get; set; }
        public decimal AccidentFactor { get; set; }
        public decimal TermFactor { get; set; }
        public decimal GradeFactor { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CalculatedAt { get; set; }

        public decimal InsuredAmount { get; set; }
        public decimal InsuredValue { get; set; }
    }
}
