using System;
using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    /// <summary>
    /// 自動車保険料の計算を行う業務ロジッククラス（decimal 完全対応版）。
    /// </summary>
    public class AutoPremiumCalculator : IAutoPremiumCalculator
    {
        public AutoPremiumCalculationResult CalculatePremium(
            Customer customer,
            AutoInsurancePolicy policy
        )
        {
            if (policy.EndDate <= policy.StartDate)
                throw new ArgumentException(
                    "契約期間が不正です。終了日は開始日より後の日付である必要があります。"
                );

            // --- 基本料率 ---
            decimal baseRate = policy.AutoModel switch
            {
                "軽自動車" => 0.015m,
                "普通車" => 0.02m,
                "高級車" => 0.03m,
                _ => 0.02m,
            };

            // --- 年齢補正 ---
            decimal ageFactor = policy.DriverAgeCategory switch
            {
                "20代" => 1.4m,
                "30代" => 1.2m,
                "40代" => 1.0m,
                "50代以上" => 1.1m,
                _ => 1.0m,
            };

            // --- 車齢補正 ---
            int carAge = DateTime.Now.Year - policy.AutoAge;
            decimal carAgeFactor = carAge switch
            {
                <= 3 => 1.0m,
                <= 10 => 1.1m,
                _ => 1.25m,
            };

            // --- 利用目的補正 ---
            decimal usageFactor = policy.UsageType switch
            {
                "通勤" => 1.1m,
                "業務" => 1.3m,
                "レジャー" => 1.0m,
                _ => 1.0m,
            };

            // --- 事故歴補正 ---
            decimal accidentFactor =
                policy.AccidentHistoryCount > 0
                    ? 1.2m + (0.1m * policy.AccidentHistoryCount)
                    : 1.0m;

            // --- 等級補正 ---
            decimal gradeFactor = 1.0m - (policy.GradeLevel - 6) * 0.03m;
            // decimal 用に Math.Clamp の代わり
            if (gradeFactor < 0.6m)
                gradeFactor = 0.6m;
            if (gradeFactor > 1.3m)
                gradeFactor = 1.3m;

            // --- 契約期間補正 ---
            int termYears = Math.Max(1, (policy.EndDate.Year - policy.StartDate.Year));
            decimal termFactor = 1.0m - ((termYears - 1) * 0.02m);
            if (termFactor < 0.9m)
                termFactor = 0.9m;

            // --- 総合補正率 ---
            decimal totalFactor =
                ageFactor * carAgeFactor * usageFactor * accidentFactor * gradeFactor * termFactor;

            // --- 年間保険料 ---
            decimal annualPremium = policy.CoverageAmount * baseRate * totalFactor;
            annualPremium = Math.Round(annualPremium, 0, MidpointRounding.AwayFromZero); // decimal 用

            // --- 結果作成 ---
            var result = new AutoPremiumCalculationResult
            {
                CustomerId = customer.CustomerId,
                CoverageAmount = policy.CoverageAmount,
                AnnualPremium = annualPremium,
                BaseRate = baseRate,
                AgeFactor = ageFactor,
                AutoAgeFactor = carAgeFactor,
                UsageFactor = usageFactor,
                AccidentFactor = accidentFactor,
                TermFactor = termFactor,
                GradeFactor = gradeFactor,
                StartDate = policy.StartDate,
                EndDate = policy.EndDate,
                CalculatedAt = DateTime.Now,
                InsuredAmount = policy.CoverageAmount,
                InsuredValue = policy.CoverageAmount, // 仮で同額
            };

            return result;
        }
    }
}
