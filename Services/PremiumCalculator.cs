using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    public class PremiumCalculator : IPremiumCalculator
    {
        public PremiumCalculationResult CalculatePremium(Customer customer, LifeInsurancePolicy lifeInsurancePolicy)
        {
            decimal baseRate = 0.02m;

            // 年齢による補正
            int age = customer.GetAge();
            decimal ageFactor = age <= 30 ? 1.0m :
                                age <= 50 ? 1.5m :
                                2.0m;

            // 性別補正
            decimal genderFactor = 1.0m;
            if (!string.IsNullOrEmpty(customer.Gender))
            {
                if (customer.Gender.Equals("男性", StringComparison.OrdinalIgnoreCase))
                {
                    genderFactor = 1.2m;
                }
                else if (customer.Gender.Equals("女性", StringComparison.OrdinalIgnoreCase))
                {
                    genderFactor = 1.0m;
                }
            }

            // 契約期間補正
            int termYears = (lifeInsurancePolicy.EndDate.Year - lifeInsurancePolicy.StartDate.Year);
            decimal termFactor = 1.0m + (termYears / 10) * 0.05m;

            // 年間保険料の計算
            decimal annualPremium = lifeInsurancePolicy.CoverageAmount
                                  * baseRate
                                  * ageFactor
                                  * genderFactor
                                  * termFactor;

            return new PremiumCalculationResult
            {
                CustomerId = customer.CustomerId,
                PolicyId = lifeInsurancePolicy.PolicyId,
                StartDate = lifeInsurancePolicy.StartDate,
                EndDate = lifeInsurancePolicy.EndDate,
                BaseRate = baseRate,
                AgeFactor = ageFactor,
                GenderFactor = genderFactor,
                TermFactor = termFactor,
                CoverageAmount = lifeInsurancePolicy.CoverageAmount,
                AnnualPremium = Math.Round(annualPremium, 0),
                CalculatedAt = DateTime.Now
            };
        }
    }
}