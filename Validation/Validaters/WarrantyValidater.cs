using System.ComponentModel.DataAnnotations;

namespace Validation.Validaters
{
    public static class WarrantyValidater
    {
        // This method validates the warranty period value
        public static ValidationResult? MustBe12_24_36(int value)
        {
            // Check if the warranty period value is one of the allowed numbers:
            // 0 months (no warranty), 12 months, 24 months, or 36 months
            return (value == 0 || value == 12 || value == 24 || value == 36)
                // If the value matches one of the allowed numbers → validation passes
                ? ValidationResult.Success
                // Otherwise return a custom validation error message
                : new ValidationResult("Warrant Period Must Be 0, 12, 24, or 36 Months");
        }

    }
}
