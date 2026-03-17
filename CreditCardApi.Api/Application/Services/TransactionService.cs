using System;
using System.Threading.Tasks;
using CreditCardApi.Application.Exceptions;
using CreditCardApi.Domain.Entities;
using CreditCardApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditCardApi.Application.Services
{
    public class TransactionService
    {
        private readonly AppDbContext _context;
        private readonly ICurrencyService _currencyService;

          public TransactionService(AppDbContext context, ICurrencyService currencyService)
    {
        _context = context;
        _currencyService = currencyService;
    }

        /// <summary>
        /// Adds a transaction to a card.
        /// </summary>
        public async Task<Transaction> AddTransaction(
            Guid cardId, string description, DateTime transactionDate, decimal amount, string currency)
        {
            if (amount <= 0)
                throw new BadRequestException("Transaction amount must be greater than zero.");

            // Validate currency against Treasury API before saving
            await _currencyService.ValidateCurrencyAsync(currency);

            var card = await _context.Cards.FindAsync(cardId);
            if (card == null)
                throw new NotFoundException($"Card with Id '{cardId}' not found.");

            var transaction = new Transaction(cardId, description, transactionDate, amount, currency);
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        /// <summary>
        /// Retrieves a transaction by its ID.
        /// </summary>
        public async Task<Transaction> GetTransaction(Guid transactionId)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);

            if (transaction == null)
                throw new NotFoundException($"Transaction with Id '{transactionId}' not found.");

            return transaction;
        }
    }
}