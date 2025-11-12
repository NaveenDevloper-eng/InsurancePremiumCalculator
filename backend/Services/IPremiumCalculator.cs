using InsurancePremium.API.Models;

namespace InsurancePremium.API.Services
{
    public interface IPremiumCalculator
    {
        /// <summary>
        /// Calculates the monthly premium and returns a detailed result object.
        /// This method validates inputs and throws ArgumentException for invalid arguments.
        /// </summary>
        MonthlyPremiumResult CalculateMonthlyPremium(PremiumRequest request);
    }
}
