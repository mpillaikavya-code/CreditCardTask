using System;
using System.Threading.Tasks;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CreditCardApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly TransactionService _transactionService;
        private readonly ICurrencyService _currencyService;

        public TransactionsController(TransactionService transactionService, ICurrencyService currencyService)
        {
            _transactionService = transactionService;
            _currencyService = currencyService;
        }

        /// <summary>
        /// Add a new transaction
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TransactionResponseDto>> AddTransaction([FromBody] CreateTransactionDto dto)
        {
            var transaction = await _transactionService.AddTransaction(
                dto.CardId,
                dto.Description,
                dto.TransactionDate,
                dto.Amount,
                dto.Currency
            );

            var response = new TransactionResponseDto
            {
                Id = transaction.Id,
                CardId = transaction.CardId,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                Amount = transaction.Amount,
                Currency = transaction.Currency
            };

            return CreatedAtAction(nameof(GetTransaction), new { transactionId = transaction.Id }, response);
        }

        /// <summary>
        /// Get a transaction, optionally converted to a target currency
        /// </summary>
        [HttpGet("{transactionId:guid}")]
        public async Task<ActionResult<TransactionWithConversionDto>> GetTransaction(Guid transactionId, [FromQuery] string? currency = null)
        {
            var transaction = await _transactionService.GetTransaction(transactionId);

            if (!string.IsNullOrEmpty(currency))
            {
                var converted = await _currencyService.ConvertTransaction(transaction, currency);
                return Ok(converted);
            }

            var response = new TransactionWithConversionDto
            {
                Id = transaction.Id,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                OriginalAmount = transaction.Amount,
                OriginalCurrency = transaction.Currency,
                ConvertedAmount = transaction.Amount,
                TargetCurrency = transaction.Currency,
                ExchangeRate = 1
            };

            return Ok(response);
        }
    }
}