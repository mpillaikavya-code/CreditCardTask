using CreditCardApi.Application.Validators;
using System.ComponentModel.DataAnnotations;

namespace CreditCardApi.Tests.Unit
{
    public class CreditLimitAttributeTests
    {
        private readonly CreditLimitAttribute _attribute = new();

        [Theory]
        [InlineData(10.00)]
        [InlineData(1000.00)]
        [InlineData(1000000.00)]
        public void IsValid_ValidAmount_ReturnsSuccess(double amount)
        {
            var result = _attribute.GetValidationResult((decimal)amount, new ValidationContext(new object()));

            Assert.Equal(ValidationResult.Success, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        [InlineData(9.99)]
        public void IsValid_BelowMinimum_ReturnsError(double amount)
        {
            var result = _attribute.GetValidationResult((decimal)amount, new ValidationContext(new object()));

            Assert.NotNull(result);
            Assert.Contains("$10.00", result!.ErrorMessage);
        }

        [Fact]
        public void IsValid_AboveMaximum_ReturnsError()
        {
            var result = _attribute.GetValidationResult(1_000_001m, new ValidationContext(new object()));

            Assert.NotNull(result);
            Assert.Contains("$1,000,000.00", result!.ErrorMessage);
        }

        [Fact]
        public void IsValid_NullValue_ReturnsSuccess()
        {
            var result = _attribute.GetValidationResult(null, new ValidationContext(new object()));

            Assert.Equal(ValidationResult.Success, result);
        }

        [Fact]
        public void IsValid_NonDecimalValue_ReturnsError()
        {
            var result = _attribute.GetValidationResult("invalid", new ValidationContext(new object()));

            Assert.NotNull(result);
            Assert.Contains("valid decimal number", result!.ErrorMessage);
        }
    }
}