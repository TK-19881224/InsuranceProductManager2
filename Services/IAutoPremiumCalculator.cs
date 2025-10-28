using InsuranceProductManager2.Models;

namespace InsuranceProductManager2.Services
{
    public interface IAutoPremiumCalculator
    {
        AutoPremiumCalculationResult CalculatePremium(Customer customer, AutoInsurancePolicy policy);
    }
}