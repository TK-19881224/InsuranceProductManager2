using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    [Table("PremiumCalculationResults")]
    public class PremiumCalculationResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResultId { get; set; }   // 主キーは別に用意する

        [Required]
        public int CustomerId { get; set; } // 外部キー（顧客）

        public int PolicyId { get; set; }
        public decimal CoverageAmount { get; set; }
        public decimal AnnualPremium { get; set; }
        public decimal BaseRate { get; set; }
        public decimal AgeFactor { get; set; }
        public decimal GenderFactor { get; set; }
        public decimal TermFactor { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CalculatedAt { get; set; } = DateTime.Now;
        // 👇 ナビゲーションプロパティを追加
        public Customer Customer { get; set; } = null!;
    }
}