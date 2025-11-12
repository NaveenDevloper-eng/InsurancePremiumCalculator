using System.Globalization;

namespace InsurancePremium.API.Models
{
    public class ValidationResult
    {
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = new();
    }

    public class PremiumRequest
    {
        // All fields are mandatory
        public string? Name { get; set; }
        public int? AgeNextBirthday { get; set; }
        // Expected in mm/YYYY (example: 02/1985)
        public string? DateOfBirth { get; set; }
        public string? UsualOccupation { get; set; }
        public decimal? DeathSumInsured { get; set; }

        public ValidationResult Validate()
        {
            var res = new ValidationResult();

            if (string.IsNullOrWhiteSpace(Name))
            {
                res.IsValid = false;
                res.Errors.Add("Name is required.");
            }

            if (!AgeNextBirthday.HasValue)
            {
                res.IsValid = false;
                res.Errors.Add("AgeNextBirthday is required.");
            }
            else if (AgeNextBirthday < 0 || AgeNextBirthday > 120)
            {
                res.IsValid = false;
                res.Errors.Add("AgeNextBirthday must be between 0 and 120.");
            }

            if (string.IsNullOrWhiteSpace(DateOfBirth))
            {
                res.IsValid = false;
                res.Errors.Add("DateOfBirth is required (mm/YYYY).");
            }
            else
            {
                if (!TryParseDob(DateOfBirth, out var dt))
                {
                    res.IsValid = false;
                    res.Errors.Add("DateOfBirth must be in format mm/YYYY (e.g. 02/1985).");
                }
            }

            if (string.IsNullOrWhiteSpace(UsualOccupation))
            {
                res.IsValid = false;
                res.Errors.Add("UsualOccupation is required.");
            }

            if (!DeathSumInsured.HasValue)
            {
                res.IsValid = false;
                res.Errors.Add("DeathSumInsured is required.");
            }
            else if (DeathSumInsured <= 0)
            {
                res.IsValid = false;
                res.Errors.Add("DeathSumInsured must be a positive number.");
            }

            return res;
        }

        public static bool TryParseDob(string mmyyyy, out DateTime result)
        {
            result = default;
            if (string.IsNullOrWhiteSpace(mmyyyy)) return false;

            // Accept formats like M/yyyy or MM/yyyy
            var formats = new[] { "M/yyyy", "MM/yyyy" };
            return DateTime.TryParseExact(mmyyyy, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }
    }
}
