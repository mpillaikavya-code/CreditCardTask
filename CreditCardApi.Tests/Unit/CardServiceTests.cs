using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Exceptions;
using CreditCardApi.Application.Services;
using CreditCardApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CreditCardApi.Tests.Unit
{
    public class CardServiceTests
    {
        private readonly AppDbContext _context;
        private readonly Mock<ICurrencyService> _currencyServiceMock;
        private readonly CardService _cardService;

        public CardServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _currencyServiceMock = new Mock<ICurrencyService>();
            _cardService = new CardService(_context, _currencyServiceMock.Object);
        }

        // CreateCard tests
        [Fact]
        public async Task CreateCard_ValidCreditLimit_ReturnsCard()
        {
            var card = await _cardService.CreateCard(1000m);

            Assert.NotNull(card);
            Assert.NotEqual(Guid.Empty, card.Id);
            Assert.Equal(1000m, card.CreditLimit);
        }

        [Fact]
        public async Task CreateCard_ZeroCreditLimit_ThrowsBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(
                () => _cardService.CreateCard(0m));
        }

        [Fact]
        public async Task CreateCard_NegativeCreditLimit_ThrowsBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(
                () => _cardService.CreateCard(-100m));
        }

        [Fact]
        public async Task CreateCard_SavesCardToDatabase()
        {
            var card = await _cardService.CreateCard(1000m);

            var saved = await _context.Cards.FindAsync(card.Id);
            Assert.NotNull(saved);
            Assert.Equal(1000m, saved!.CreditLimit);
        }

        // GetCard tests
        [Fact]
        public async Task GetCard_ExistingCard_ReturnsCard()
        {
            var created = await _cardService.CreateCard(1000m);

            var fetched = await _cardService.GetCard(created.Id);

            Assert.Equal(created.Id, fetched.Id);
            Assert.Equal(1000m, fetched.CreditLimit);
        }

        [Fact]
        public async Task GetCard_NonExistentCard_ThrowsNotFoundException()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _cardService.GetCard(Guid.NewGuid()));
        }

        // GetAvailableBalance tests
        [Fact]
        public async Task GetAvailableBalance_NoTransactions_ReturnsFullCreditLimit()
        {
            var card = await _cardService.CreateCard(1000m);

            var balance = await _cardService.GetAvailableBalance(card.Id);

            Assert.Equal(1000m, balance.CreditLimit);
            Assert.Equal(0m, balance.Spent);
            Assert.Equal(1000m, balance.AvailableBalance);
            Assert.Equal("USD", balance.Currency);
        }

        [Fact]
        public async Task GetAvailableBalance_WithTransactions_ReturnsReducedBalance()
        {
            var card = await _cardService.CreateCard(1000m);
            _context.Transactions.Add(new CreditCardApi.Domain.Entities.Transaction(
                card.Id, "Hotel", DateTime.UtcNow, 200m, "USD"));
            await _context.SaveChangesAsync();

            var balance = await _cardService.GetAvailableBalance(card.Id);

            Assert.Equal(1000m, balance.CreditLimit);
            Assert.Equal(200m, balance.Spent);
            Assert.Equal(800m, balance.AvailableBalance);
        }

        [Fact]
        public async Task GetAvailableBalance_WithCurrency_CallsConvertAmount()
        {
            var card = await _cardService.CreateCard(1000m);
            _currencyServiceMock
                .Setup(x => x.ConvertAmount(1000m, "USD", "Euro Zone-Euro", null))
                .ReturnsAsync(920m);

            var balance = await _cardService.GetAvailableBalance(card.Id, "Euro Zone-Euro");

            Assert.Equal(920m, balance.CreditLimit);
            Assert.Equal("Euro Zone-Euro", balance.Currency);
        }

        [Fact]
        public async Task GetAvailableBalance_NonExistentCard_ThrowsNotFoundException()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _cardService.GetAvailableBalance(Guid.NewGuid()));
        }
    }
}