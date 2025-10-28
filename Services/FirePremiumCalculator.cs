using System;
using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    public class FirePremiumCalculator : IFirePremiumCalculator
    {
        public FirePremiumCalculationResult CalculatePremium(
            Customer customer,
            FireInsurancePolicy fireInsurancePolicy
        )
        {
            decimal baseRate = 0.01m; // 火災保険の基準料率

            // 建物種類による補正
            decimal buildingFactor = fireInsurancePolicy.BuildingType switch
            {
                "鉄筋" => 1.0m,
                "木造" => 1.5m,
                _ => 1.2m,
            };

            // リスク地域補正
            decimal riskFactor = fireInsurancePolicy.RiskZone switch
            {
                "低リスク" => 0.9m,
                "高リスク" => 1.3m,
                _ => 1.0m,
            };

            // 契約期間補正
            int termYears = fireInsurancePolicy.EndDate.Year - fireInsurancePolicy.StartDate.Year;
            decimal termFactor = 1.0m + (termYears / 10) * 0.05m;

            decimal annualPremium =
                fireInsurancePolicy.CoverageAmount
                * baseRate
                * buildingFactor
                * riskFactor
                * termFactor;

            return new FirePremiumCalculationResult
            {
                CustomerId = customer.CustomerId,
                CoverageAmount = fireInsurancePolicy.CoverageAmount,
                AnnualPremium = Math.Round(annualPremium, 0),
                BaseRate = baseRate,
                BuildingFactor = buildingFactor,
                RiskZoneFactor = riskFactor,
                TermFactor = termFactor,
                StartDate = fireInsurancePolicy.StartDate,
                EndDate = fireInsurancePolicy.EndDate,
                CalculatedAt = DateTime.Now,
            };
        }
    }
}
