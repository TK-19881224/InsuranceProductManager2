using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceProductManager2.Models
{
    /// <summary>
    /// 生命保険業務用 顧客情報モデル
    /// </summary>
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "氏名（漢字）は必須です。")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FullNameKana { get; set; } // フリガナ（任意）

        public Customer()
        {
            BirthDate = DateTime.Today; // ← 本日の日付を初期値に設定
        }

        [Required(ErrorMessage = "生年月日は必須です。")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "性別は必須です。")]
        [MaxLength(10)]
        public string Gender { get; set; } = string.Empty; // "男性" "女性" "その他"

        [Required(ErrorMessage = "郵便番号は必須です。")]
        [RegularExpression(
            @"^\d{3}-\d{4}$",
            ErrorMessage = "郵便番号はXXX-XXXX形式で入力してください。"
        )]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "住所（都道府県・市区町村・番地）は必須です。")]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? Occupation { get; set; } // 職業

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 年齢を算出
        /// </summary>
        public int GetAge()
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }
    }
}
