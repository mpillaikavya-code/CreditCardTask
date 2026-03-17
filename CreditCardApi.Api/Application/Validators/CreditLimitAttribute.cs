using System;
using System.ComponentModel.DataAnnotations;

namespace CreditCardApi.Application.Validators
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CreditLimitAttribute : ValidationAttribute
    {
        private const decimal MinLimit = 10.00m;
        private const decimal MaxLimit = 1_000_000.00m;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {

            if (value == null)
                return ValidationResult.Success;

            // Type check
            if (value is not decimal creditLimit)
                return new ValidationResult("Credit limit must be a valid decimal number (e.g. 1000.00).");

            // Range check
            if (creditLimit < MinLimit)
                return new ValidationResult($"Credit limit must be at least ${MinLimit:F2}.");

            if (creditLimit > MaxLimit)
                return new ValidationResult($"Credit limit cannot exceed ${MaxLimit:N2}.");

            return ValidationResult.Success;
        }
    }
}