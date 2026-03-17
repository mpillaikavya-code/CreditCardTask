using System;
using System.Linq;
using System.Threading.Tasks;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Exceptions;
using CreditCardApi.Domain.Entities;
using CreditCardApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditCardApi.Application.Services
{
    public class CardService
    {
        private const string DefaultCurrency = "USD";

        private readonly AppDbContext _context;
        private readonly ICurrencyService _currencyService;

        public CardService(AppDbContext context, ICurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        public async Task<Card> CreateCard(decimal creditLimit)
        {
            if (creditLimit <= 0)
            {
                throw new BadRequestException("Credit limit must be greater than zero.");
            }

            var card = new Card(creditLimit);
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();
            return card;
        }

        public async Task<Card> GetCard(Guid cardId)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null)
            {
                throw new NotFoundException($"Card with id '{cardId}' was not found.");
            }
            return card;
        }

        // public async Task<Card?> GetCard(Guid cardId)
        // {
        //     return await _context.Cards.FindAsync(cardId);
        // }

        public async Task<CardBalanceDto> GetAvailableBalance(Guid cardId, string? targetCurrency = null)
        {
            var card = await GetCard(cardId);

            var transactions = await _context.Transactions
                .Where(t => t.CardId == cardId)
                .ToListAsync();

            decimal spent;
            decimal creditLimit;
            string currency;

            if (targetCurrency == null)
            {
                spent = transactions.Sum(t => t.Amount);
                creditLimit = card.CreditLimit;
                currency = DefaultCurrency;
            }
            else
            {
                await _currencyService.ValidateCurrencyAsync(targetCurrency);
                creditLimit = await _currencyService.ConvertAmount(card.CreditLimit, DefaultCurrency, targetCurrency);
                decimal convertedSpent = 0;
                foreach (var t in transactions)
                {
                    convertedSpent += await _currencyService.ConvertAmount(t.Amount, t.Currency, targetCurrency);
                }
                spent = convertedSpent;
                currency = targetCurrency;
            }

            var availableBalance = creditLimit - spent;

            return new CardBalanceDto
            {
                CreditLimit = creditLimit,
                Spent = spent,
                AvailableBalance = availableBalance,
                Currency = currency
            };
        }
    }
}
