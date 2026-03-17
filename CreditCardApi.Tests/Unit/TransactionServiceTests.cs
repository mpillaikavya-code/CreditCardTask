using CreditCardApi.Application.Exceptions;
using CreditCardApi.Application.Services;
using CreditCardApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CreditCardApi.Tests.Unit
{
    public class TransactionServiceTests
    {
        private readonly AppDbContext _context;
        private readonly Mock<ICurrencyService> _currencyServiceMock;
        private readonly TransactionService _transactionService;
        private readonly CardService _cardService;

        public TransactionServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _currencyServiceMock = new Mock<ICurrencyService>();
            _transactionService = new TransactionService(_context, _currencyServiceMock.Object);
            _cardService = new CardService(_context, _currencyServiceMock.Object);
        }

        // AddTransaction tests
        [Fact]
        public async Task AddTransaction_ValidData_ReturnsTransaction()
        {
            var card = await _cardService.CreateCard(1000m);
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("USD"))
                .Returns(Task.CompletedTask);

            var transaction = await _transactionService.AddTransaction(
                card.Id, "Hotel stay", DateTime.UtcNow, 100m, "USD");

            Assert.NotNull(transaction);
            Assert.NotEqual(Guid.Empty, transaction.Id);
            Assert.Equal(card.Id, transaction.CardId);
            Assert.Equal(100m, transaction.Amount);
            Assert.Equal("Hotel stay", transaction.Description);
            Assert.Equal("USD", transaction.Currency);
        }

        [Fact]
        public async Task AddTransaction_SavesTransactionToDatabase()
        {
            var card = await _cardService.CreateCard(1000m);
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("USD"))
                .Returns(Task.CompletedTask);

            var transaction = await _transactionService.AddTransaction(
                card.Id, "Hotel stay", DateTime.UtcNow, 100m, "USD");

            var saved = await _context.Transactions.FindAsync(transaction.Id);
            Assert.NotNull(saved);
            Assert.Equal(100m, saved!.Amount);
        }

        [Fact]
        public async Task AddTransaction_ZeroAmount_ThrowsBadRequestException()
        {
            var card = await _cardService.CreateCard(1000m);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _transactionService.AddTransaction(
                    card.Id, "Test", DateTime.UtcNow, 0m, "USD"));
        }

        [Fact]
        public async Task AddTransaction_NegativeAmount_ThrowsBadRequestException()
        {
            var card = await _cardService.CreateCard(1000m);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _transactionService.AddTransaction(
                    card.Id, "Test", DateTime.UtcNow, -50m, "USD"));
        }

        [Fact]
        public async Task AddTransaction_InvalidCardId_ThrowsNotFoundException()
        {
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("USD"))
                .Returns(Task.CompletedTask);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _transactionService.AddTransaction(
                    Guid.NewGuid(), "Test", DateTime.UtcNow, 100m, "USD"));
        }

        [Fact]
        public async Task AddTransaction_InvalidCurrency_ThrowsArgumentException()
        {
            var card = await _cardService.CreateCard(1000m);
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("INVALID"))
                .ThrowsAsync(new ArgumentException("'INVALID' is not a recognized currency."));

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _transactionService.AddTransaction(
                    card.Id, "Test", DateTime.UtcNow, 100m, "INVALID"));
        }

        // GetTransaction tests
        [Fact]
        public async Task GetTransaction_ExistingTransaction_ReturnsTransaction()
        {
            var card = await _cardService.CreateCard(1000m);
            _currencyServiceMock
                .Setup(x => x.ValidateCurrencyAsync("USD"))
                .Returns(Task.CompletedTask);

            var created = await _transactionService.AddTransaction(
                card.Id, "Hotel stay", DateTime.UtcNow, 100m, "USD");

            var fetched = await _transactionService.GetTransaction(created.Id);

            Assert.Equal(created.Id, fetched.Id);
            Assert.Equal("Hotel stay", fetched.Description);
            Assert.Equal(100m, fetched.Amount);
        }

        [Fact]
        public async Task GetTransaction_NonExistentTransaction_ThrowsNotFoundException()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _transactionService.GetTransaction(Guid.NewGuid()));
        }
    }
}