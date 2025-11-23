using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Validation.Validaters
{
    // Custom validation attribute that makes a property required
    // ONLY IF another property has a specific value.
    public class RequiredIfAttribute : ValidationAttribute
    {
        // The name of the property this validation depends on
        private readonly string _dependentProperty;

        // The value that triggers the required validation
        private readonly object? _targetValue;

        // Constructor receives the name of the dependent property
        // and the value that activates the "required" rule.
        public RequiredIfAttribute(string dependentProperty, object? targetValue)
        {
            _dependentProperty = dependentProperty;
            _targetValue = targetValue;
        }

        // The main validation logic
        // "value" = the value of the property this attribute is applied on
        // "validationContext" = context about the whole model
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Get the type of the containing model/class (ex: CreateProductRequest)
            var containerType = validationContext.ObjectInstance.GetType();

            // Get the property info (reflection) of the dependent property
            var field = containerType.GetProperty(_dependentProperty);

            // If the property name is incorrect → validation error
            if (field == null)
                return new ValidationResult($"Unknown Property: {_dependentProperty}");

            // Get the actual value of the dependent property from the model instance
            var dependentValue = field.GetValue(validationContext.ObjectInstance, null);

            // If the dependent property's value matches the target value…
            // Example: if IsReturnable == true
            if (Equals(dependentValue, _targetValue))
            {
                // Then the current property MUST NOT be null or empty
                if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} is Required.");
            }

            // Otherwise, validation passes
            return ValidationResult.Success;
        }
    }

}
