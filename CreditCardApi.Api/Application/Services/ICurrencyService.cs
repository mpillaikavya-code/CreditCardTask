using System;
using System.Threading.Tasks;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Domain.Entities;

namespace CreditCardApi.Application.Services
{
    public interface ICurrencyService
    {
        /// <summary>
        /// Converts an amount from one currency to another on a specific date (optional).
        /// </summary>
        Task<decimal> ConvertAmount(decimal amount, string fromCurrency, string toCurrency, DateTime? onDate = null);

        /// <summary>
        /// Converts a Transaction entity into a TransactionWithConversionDto using target currency.
        /// </summary>
        Task<TransactionWithConversionDto> ConvertTransaction(Transaction transaction, string targetCurrency);
        Task ValidateCurrencyAsync(string currency);
    }
}