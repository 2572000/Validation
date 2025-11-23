using System.ComponentModel.DataAnnotations;

namespace Validation.Validaters
{
    // Static class that contains custom validation logic for launch dates
    public static class LaunchDateValidater
    {
        // This method performs the validation
        // It must return either ValidationResult.Success OR a new ValidationResult with an error message
        public static ValidationResult? MustBeTodayOrFuture(DateTime launchDate)
        {
            // Check if the provided launch date is earlier than today's date (in UTC)
            // DateTime.UtcNow.Date gives today's date without time (00:00:00)
            if (launchDate < DateTime.UtcNow.Date)
            {
                // If launch date is in the past, return an error with a custom message
                return new ValidationResult("Launch Date Cannot Be In The Past");
            }

            // If launch date is today or in the future, validation is successful
            return ValidationResult.Success;
        }
    }

}
