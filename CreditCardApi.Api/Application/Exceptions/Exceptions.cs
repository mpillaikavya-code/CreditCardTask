namespace CreditCardApi.Application.Exceptions
{
    // 404 Not Found
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // 400 Bad Request
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message) { }
    }

    public class InvalidCurrencyException : BadRequestException
    {
        public InvalidCurrencyException(string currency)
            : base($"'{currency}' is not a recognized currency. " +
                   "Use the full country-currency description, e.g. 'United Arab Emirates-Dirham', 'Euro Zone-Euro'.")
        {
        }
    }

    public class CurrencyRateNotFoundException : BadRequestException
    {
        public CurrencyRateNotFoundException(string currency, DateTime date)
            : base($"No exchange rate found for '{currency}' on or before {date:yyyy-MM-dd}.")
        {
        }
    }
}