using System;

namespace CreditCardApi.Application.DTOs
{
    public class CardResponseDto
    {
        public Guid Id { get; set; }
        public decimal CreditLimit { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}