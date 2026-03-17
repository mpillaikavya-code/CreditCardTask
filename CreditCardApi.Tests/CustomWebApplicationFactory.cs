using CreditCardApi.Application.Services;
using CreditCardApi.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CreditCardApi.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = "TestDb_" + Guid.NewGuid();
        public Mock<ICurrencyService> CurrencyServiceMock { get; } = new Mock<ICurrencyService>();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the entire DbContext registration including Sqlite provider
                var descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                        d.ServiceType == typeof(DbContextOptions) ||
                        d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true ||
                        d.ServiceType.FullName?.Contains("DbContext") == true)
                    .ToList();

                foreach (var d in descriptorsToRemove)
                    services.Remove(d);

                // Add fresh InMemory database
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase(_dbName),
                    ServiceLifetime.Scoped);

                // Remove real CurrencyService
                var currencyDescriptors = services
                    .Where(d =>
                        d.ServiceType == typeof(ICurrencyService) ||
                        d.ImplementationType == typeof(CurrencyService))
                    .ToList();
                foreach (var d in currencyDescriptors)
                    services.Remove(d);

                // Replace with mock
                CurrencyServiceMock
                    .Setup(x => x.ValidateCurrencyAsync(It.IsAny<string>()))
                    .Returns(Task.CompletedTask);
                CurrencyServiceMock
                    .Setup(x => x.ConvertAmount(
                        It.IsAny<decimal>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<DateTime?>()))
                    .ReturnsAsync((decimal amount, string from, string to, DateTime? date) => amount);

                services.AddSingleton(CurrencyServiceMock.Object);
            });

            builder.UseEnvironment("Development");
        }
    }
}