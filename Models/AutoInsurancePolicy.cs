using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    public class AutoInsurancePolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PolicyId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string AutoModel { get; set; } = string.Empty;

        [Required]
        public decimal CoverageAmount { get; set; } // 補償額

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string UsageType { get; set; } = string.Empty;

        public int AutoAge { get; set; } // 車齢
        public string DriverAgeCategory { get; set; } = string.Empty;
        public int AccidentHistoryCount { get; set; }
        public int GradeLevel { get; set; }

        public double InsuredAmount { get; set; } // 補償額
        public double InsuredValue { get; set; } // 保険対象価値
    }
}
