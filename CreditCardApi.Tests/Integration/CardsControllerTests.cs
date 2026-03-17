using System.Net;
using System.Net.Http.Json;
using CreditCardApi.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CreditCardApi.Tests.Integration
{
    public class CardsControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public CardsControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateCard_ValidRequest_Returns201()
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = 1000.00 });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var card = await response.Content.ReadFromJsonAsync<CardResponseDto>();
            Assert.NotNull(card);
            Assert.NotEqual(Guid.Empty, card!.Id);
            Assert.Equal(1000.00m, card.CreditLimit);
        }

        [Fact]
        public async Task CreateCard_NegativeCreditLimit_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = -100 });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateCard_ZeroCreditLimit_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = 0 });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateCard_StringCreditLimit_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = "hhh" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateCard_MissingBody_Returns400()
        {
            var response = await _client.PostAsync("/api/cards",
                new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetCard_ExistingCard_Returns200()
        {
            var createResponse = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = 1000.00 });
            var card = await createResponse.Content.ReadFromJsonAsync<CardResponseDto>();

            var response = await _client.GetAsync($"/api/cards/{card!.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var fetched = await response.Content.ReadFromJsonAsync<CardResponseDto>();
            Assert.Equal(card.Id, fetched!.Id);
            Assert.Equal(1000.00m, fetched.CreditLimit);
        }

        [Fact]
        public async Task GetCard_NonExistentCard_Returns404()
        {
            var response = await _client.GetAsync($"/api/cards/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetBalance_NoTransactions_ReturnsFullCreditLimit()
        {
            var createResponse = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = 1000.00 });
            var card = await createResponse.Content.ReadFromJsonAsync<CardResponseDto>();

            var response = await _client.GetAsync($"/api/cards/{card!.Id}/balance");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var balance = await response.Content.ReadFromJsonAsync<CardBalanceDto>();
            Assert.Equal(1000.00m, balance!.CreditLimit);
            Assert.Equal(0m, balance.Spent);
            Assert.Equal(1000.00m, balance.AvailableBalance);
            Assert.Equal("USD", balance.Currency);
        }

        [Fact]
        public async Task GetBalance_NonExistentCard_Returns404()
        {
            var response = await _client.GetAsync($"/api/cards/{Guid.NewGuid()}/balance");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Debug_CreateCard_ShowError()
        {
            var response = await _client.PostAsJsonAsync("/api/cards", new { creditLimit = 1000.00 });
            var content = await response.Content.ReadAsStringAsync();

            // This will show us the actual error message
            Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}, Body: {content}");
        }
    }
}