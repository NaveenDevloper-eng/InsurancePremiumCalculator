using InsurancePremium.API.Models;

namespace InsurancePremium.API.Services
{
    public class MonthlyPremiumResult
    {
        public decimal MonthlyPremium { get; set; }
        public decimal AnnualPremium { get; set; }
        public decimal OccupationFactor { get; set; }
        public string OccupationRating { get; set; } = string.Empty;
        public int AgeUsed { get; set; }
    }

    public interface IOccupationMappings
    {
        IReadOnlyDictionary<string, string> OccupationToRating { get; }
        IReadOnlyDictionary<string, decimal> RatingToFactor { get; }
    }

    public class OccupationMappings : IOccupationMappings
    {
        // Map occupations to ratings (case-insensitive keys)
        public IReadOnlyDictionary<string, string> OccupationToRating { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Cleaner"] = "Light Manual",
            ["Doctor"] = "Professional",
            ["Author"] = "White Collar",
            ["Farmer"] = "Heavy Manual",
            ["Mechanic"] = "Heavy Manual",
            ["Florist"] = "Light Manual",
            ["Other"] = "Heavy Manual",
        };

        public IReadOnlyDictionary<string, decimal> RatingToFactor { get; } = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["Professional"] = 1.5m,
            ["White Collar"] = 2.25m,
            ["Light Manual"] = 11.50m,
            ["Heavy Manual"] = 31.75m,
        };
    }

    public class PremiumCalculator : IPremiumCalculator
    {
        private readonly IOccupationMappings _mappings;

        public PremiumCalculator()
        {
            _mappings = new OccupationMappings();
        }

        /// <summary>
        /// Assumptions:
        /// - MonthlyPremium = (DeathSumInsured * OccupationFactor * Age) / 1000
        ///   This is derived from the provided formula where the *12 appears to produce an annual amount.
        /// - Age used = AgeNextBirthday as provided by the user.
        /// </summary>
        public MonthlyPremiumResult CalculateMonthlyPremium(PremiumRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            // Re-validate (defensive)
            var validation = request.Validate();
            if (!validation.IsValid)
                throw new ArgumentException(string.Join("; ", validation.Errors));

            var occ = request.UsualOccupation!.Trim();
            if (!_mappings.OccupationToRating.TryGetValue(occ, out var rating))
            {
                // If occupation not found, treat as 'Other' -> Heavy Manual as per requirements
                rating = "Heavy Manual";
            }

            if (!_mappings.RatingToFactor.TryGetValue(rating, out var factor))
            {
                throw new ArgumentException($"No factor configured for rating '{rating}'.");
            }

            var age = request.AgeNextBirthday!.Value;
            if (age <= 0 || age > 120) throw new ArgumentException("AgeNextBirthday is out of range.");

            var cover = request.DeathSumInsured!.Value;
            if (cover <= 0) throw new ArgumentException("DeathSumInsured must be positive.");

            // Monthly premium formula (see README for assumption rationale)
            // monthly = (DeathSumInsured * factor * age) / 1000
            decimal monthly = Math.Round((cover * factor * age) / 1000m, 2);
            decimal annual = Math.Round(monthly * 12m, 2);

            return new MonthlyPremiumResult
            {
                MonthlyPremium = monthly,
                AnnualPremium = annual,
                OccupationFactor = factor,
                OccupationRating = rating,
                AgeUsed = age
            };
        }
    }
}
