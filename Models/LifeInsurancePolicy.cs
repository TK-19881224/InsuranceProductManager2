using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    /// <summary>
    /// 生命保険契約モデル
    /// </summary>
    public class LifeInsurancePolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PolicyId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        [Required(ErrorMessage = "保険商品名は必須です。")]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "契約開始日は必須です。")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "契約終了日は必須です。")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "保険金額は必須です。")]
        [Range(100000, 100000000, ErrorMessage = "保険金額は10万円以上1億円以下で設定してください。")]
        public decimal CoverageAmount { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 契約期間（年数）
        /// </summary>
        public int GetContractYears()
        {
            return (EndDate.Year - StartDate.Year);
        }

        /// <summary>
        /// 契約が失効しているか
        /// </summary>
        public bool IsExpired()
        {
            return DateTime.Today > EndDate;
        }
    }
}