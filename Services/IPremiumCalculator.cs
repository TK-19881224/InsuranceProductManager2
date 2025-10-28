using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    public interface IPremiumCalculator
    {
        PremiumCalculationResult CalculatePremium(Customer customer, LifeInsurancePolicy lifeInsurancePolicy);
    }
}