using InsurancePremium.API.Models;
using InsurancePremium.API.Services;
using Xunit;
using System;

namespace InsurancePremium.API.Tests
{
    public class PremiumCalculatorTests
    {
        private readonly PremiumCalculator _calculator = new();

        [Fact]
        public void CalculateMonthlyPremium_HappyPath_ReturnsExpected()
        {
            var req = new PremiumRequest
            {
                Name = "John Doe",
                AgeNextBirthday = 30,
                DateOfBirth = "01/1995",
                UsualOccupation = "Doctor",
                DeathSumInsured = 100000m
            };

            var res = _calculator.CalculateMonthlyPremium(req);

            // occupation "Doctor" -> Professional -> factor 1.5
            // monthly = (100000 * 1.5 * 30) / 1000 = 4500
            Assert.Equal(4500m, res.MonthlyPremium);
            Assert.Equal(54000m, res.AnnualPremium);
            Assert.Equal("Professional", res.OccupationRating);
            Assert.Equal(1.5m, res.OccupationFactor);
        }

        [Fact]
        public void CalculateMonthlyPremium_NegativeCover_Throws()
        {
            var req = new PremiumRequest
            {
                Name = "Jane",
                AgeNextBirthday = 25,
                DateOfBirth = "05/2000",
                UsualOccupation = "Cleaner",
                DeathSumInsured = -1000m
            };

            Assert.Throws<ArgumentException>(() => _calculator.CalculateMonthlyPremium(req));
        }

        [Fact]
        public void CalculateMonthlyPremium_UnknownOccupation_TreatedAsHeavyManual()
        {
            var req = new PremiumRequest
            {
                Name = "Alex",
                AgeNextBirthday = 40,
                DateOfBirth = "08/1985",
                UsualOccupation = "AlienOccupation",
                DeathSumInsured = 50000m
            };

            var res = _calculator.CalculateMonthlyPremium(req);
            // Heavy Manual factor = 31.75
            var expected = Math.Round((50000m * 31.75m * 40m) / 1000m, 2);
            Assert.Equal(expected, res.MonthlyPremium);
            Assert.Equal("Heavy Manual", res.OccupationRating);
        }

        [Fact]
        public void CalculateMonthlyPremium_InvalidAge_Throws()
        {
            var req = new PremiumRequest
            {
                Name = "Old",
                AgeNextBirthday = 130,
                DateOfBirth = "01/1890",
                UsualOccupation = "Author",
                DeathSumInsured = 10000m
            };

            Assert.Throws<ArgumentException>(() => _calculator.CalculateMonthlyPremium(req));
        }
    }
}
