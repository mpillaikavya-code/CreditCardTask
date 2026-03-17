using System;

namespace CreditCardApi.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; private set; }
        public Guid CardId { get; private set; }
        public string Description { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }

        // Navigation property
        public Card Card { get; private set; } = null!;

        public Transaction(Guid cardId, string description, DateTime transactionDate, decimal amount, string currency)
        {
            Id = Guid.NewGuid();
            CardId = cardId;
            Description = description;
            TransactionDate = transactionDate;
            Amount = amount;
            Currency = currency;
        }
    }
}