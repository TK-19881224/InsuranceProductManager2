using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    public interface IFirePremiumCalculator
    {
        FirePremiumCalculationResult CalculatePremium(Customer customer, FireInsurancePolicy fireInsurancePolicy);
    }
}