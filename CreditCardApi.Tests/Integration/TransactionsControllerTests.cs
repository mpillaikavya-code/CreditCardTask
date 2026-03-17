using System.Net;
using System.Net.Http.Json;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Services;
using Moq;

namespace CreditCardApi.Tests.Integration
{
    public class TransactionsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly Mock<ICurrencyService> _currencyServiceMock;

        public TransactionsControllerTests(CustomWebApplicationFactory factory)
        {
            // Use the mock exposed by the factory — same instance, same database
            _currencyServiceMock = factory.CurrencyServiceMock;
            _client = factory.CreateClient();
        }

        private async Task<CardResponseDto> CreateCardAsync(decimal creditLimit = 1000m)
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit });
            return (await response.Content.ReadFromJsonAsync<CardResponseDto>())!;
        }

        [Fact]
        public async Task AddTransaction_ValidRequest_Returns201()
        {
            var card = await CreateCardAsync();

            var response = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = card.Id,
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = 100.00,
                currency = "USD"
            });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var transaction = await response.Content.ReadFromJsonAsync<TransactionResponseDto>();
            Assert.NotNull(transaction);
            Assert.NotEqual(Guid.Empty, transaction!.Id);
            Assert.Equal(card.Id, transaction.CardId);
            Assert.Equal(100.00m, transaction.Amount);
        }

        [Fact]
        public async Task AddTransaction_InvalidCardId_Returns404()
        {
            var response = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = Guid.NewGuid(),
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = 100.00,
                currency = "USD"
            });

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task AddTransaction_ZeroAmount_Returns400()
        {
            var card = await CreateCardAsync();

            var response = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = card.Id,
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = 0,
                currency = "USD"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AddTransaction_NegativeAmount_Returns400()
        {
            var card = await CreateCardAsync();

            var response = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = card.Id,
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = -50,
                currency = "USD"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AddTransaction_InvalidCurrency_Returns400()
        {
            var card = await CreateCardAsync();
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("INVALID"))
                .ThrowsAsync(new ArgumentException("'INVALID' is not a recognized currency."));

            var response = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = card.Id,
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = 100,
                currency = "INVALID"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetTransaction_ExistingTransaction_Returns200()
        {
            var card = await CreateCardAsync();
            var createResponse = await _client.PostAsJsonAsync("/api/transactions", new
            {
                cardId = card.Id,
                description = "Hotel stay",
                transactionDate = DateTime.UtcNow,
                amount = 100.00,
                currency = "USD"
            });
            var transaction = await createResponse.Content.ReadFromJsonAsync<TransactionResponseDto>();

            var response = await _client.GetAsync($"/api/transactions/{transaction!.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var fetched = await response.Content.ReadFromJsonAsync<TransactionWithConversionDto>();
            Assert.Equal(transaction.Id, fetched!.Id);
            Assert.Equal(100.00m, fetched.OriginalAmount);
        }

        [Fact]
        public async Task GetTransaction_NonExistentTransaction_Returns404()
        {
            var response = await _client.GetAsync($"/api/transactions/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}