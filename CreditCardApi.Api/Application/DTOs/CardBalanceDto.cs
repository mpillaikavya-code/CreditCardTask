namespace CreditCardApi.Application.DTOs
{
    public class CardBalanceDto
    {
        public decimal CreditLimit { get; set; }
        public decimal Spent { get; set; }
        public decimal AvailableBalance { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}