using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Exceptions;
using CreditCardApi.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CreditCardApi.Application.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;
        private readonly IMemoryCache _cache;

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _logger = logger;
            _cache = cache;
        }

        public async Task<decimal> ConvertAmount(decimal amount, string fromCurrency, string toCurrency, DateTime? onDate = null)
        {
            if (fromCurrency.Equals(toCurrency, StringComparison.OrdinalIgnoreCase))
                return amount;

            DateTime date = onDate ?? DateTime.UtcNow;

            decimal fromRate = await GetRateOrThrowAsync(fromCurrency, date);
            decimal toRate = await GetRateOrThrowAsync(toCurrency, date);
            decimal result = fromCurrency.Equals("USD", StringComparison.OrdinalIgnoreCase)
            ? amount * toRate
            : toCurrency.Equals("USD", StringComparison.OrdinalIgnoreCase)
                ? amount / fromRate
                : (amount / fromRate) * toRate;

            _logger.LogDebug("{From}→{To}: {Amount} * {Rate} = {Result}", fromCurrency, toCurrency, amount, toRate, result);
            return Math.Round(result, 2);
        }

        private async Task<decimal> GetRateOrThrowAsync(string currency, DateTime date)
        {
            if (currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
                return 1m;

            DateTime sixMonthsAgo = date.AddMonths(-6);

            var (rate, recordDate) = await FetchRate(currency, date);

            if (rate == null || recordDate < sixMonthsAgo)
                throw new CurrencyRateNotFoundException(currency, date);

            return rate.Value;
        }

        private async Task<(decimal? rate, DateTime? recordDate)> FetchRate(string currency, DateTime date)
        {
            string encoded = Uri.EscapeDataString(currency);
            string url = "https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange" +
                         $"?format=json&fields=country_currency_desc,exchange_rate,record_date" +
                         $"&filter=country_currency_desc:in:({encoded}),record_date:lte:{date:yyyy-MM-dd}" +
                         $"&sort=-record_date&page[size]=1";

            _logger.LogDebug("Fetching Treasury rate for '{Currency}' on {Date}", currency, date);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var dataArray = doc.RootElement.GetProperty("data").EnumerateArray().ToList();
            if (!dataArray.Any())
                return (null, null);

            var entry = dataArray.First();
            decimal rate = decimal.Parse(entry.GetProperty("exchange_rate").GetString()!);
            DateTime recordDate = DateTime.Parse(entry.GetProperty("record_date").GetString()!);

            return (rate, recordDate);
        }

        public async Task<TransactionWithConversionDto> ConvertTransaction(Transaction transaction, string targetCurrency)
        {
            decimal convertedAmount = await ConvertAmount(
                transaction.Amount,
                transaction.Currency,
                targetCurrency,
                transaction.TransactionDate);

            decimal exchangeRate = transaction.Amount == 0
                ? 0
                : Math.Round(convertedAmount / transaction.Amount, 6);

            return new TransactionWithConversionDto
            {
                Id = transaction.Id,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                OriginalAmount = transaction.Amount,
                OriginalCurrency = transaction.Currency,
                ConvertedAmount = convertedAmount,
                TargetCurrency = targetCurrency,
                ExchangeRate = exchangeRate
            };
        }

        public async Task ValidateCurrencyAsync(string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new BadRequestException("Currency cannot be empty.");

            if (currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
                return;

            string cacheKey = $"treasury_currency_{currency}";

            if (_cache.TryGetValue(cacheKey, out bool isValid))
            {
                if (!isValid)
                    throw new InvalidCurrencyException(currency);
                return;
            }

            string encoded = Uri.EscapeDataString(currency);
            string url = "https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange" +
                         $"?format=json&fields=country_currency_desc" +
                         $"&filter=country_currency_desc:in:({encoded})&page[size]=1";

            _logger.LogDebug("Validating currency '{Currency}' via Treasury API", currency);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var found = doc.RootElement.GetProperty("data").EnumerateArray().Any();

            _cache.Set(cacheKey, found, TimeSpan.FromHours(24));

            if (!found)
                throw new InvalidCurrencyException(currency);
        }

        public async Task<IEnumerable<string>> GetSupportedCurrenciesAsync(string? search = null)
        {
            string cacheKey = $"treasury_currencies_{search ?? "all"}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cached))
                return cached!;

            string url = "https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange" +
                         "?format=json&fields=country_currency_desc&sort=country_currency_desc&page[size]=200";

            if (!string.IsNullOrWhiteSpace(search))
                url += $"&filter=country_currency_desc:in:({Uri.EscapeDataString(search)})";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var currencies = doc.RootElement
                .GetProperty("data")
                .EnumerateArray()
                .Select(e => e.GetProperty("country_currency_desc").GetString()!)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            _cache.Set(cacheKey, currencies, TimeSpan.FromHours(24));

            return currencies;
        }


    }
}