using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    public class FireInsurancePolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PolicyId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public decimal CoverageAmount { get; set; } // 保険金額

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        // 例: 建物構造（木造/鉄筋など）
        public string? BuildingType { get; set; }

        // 例: 所在地の火災リスク地域区分
        public string? RiskZone { get; set; }
    }
}