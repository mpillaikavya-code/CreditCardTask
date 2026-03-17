using System;
using System.Collections.Generic;

namespace CreditCardApi.Domain.Entities
{
    public class Card
    {
        public Guid Id { get; private set; }
        public decimal CreditLimit { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation property for EF Core
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

        public Card(decimal creditLimit)
        {
            Id = Guid.NewGuid();
            CreditLimit = creditLimit;
            CreatedAt = DateTime.UtcNow;
        }
    }
}