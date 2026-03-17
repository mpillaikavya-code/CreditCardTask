using CreditCardApi.Application.Services;
using CreditCardApi.Infrastructure.Data;
using CreditCardApi.Api.Filters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace CreditCardApi.Api.Extensions
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")
                    ?? "Data Source=creditcard.db"));

            services.AddScoped<CardService>();
            services.AddScoped<TransactionService>();
            services.AddMemoryCache();
            services.AddHttpClient<ICurrencyService, CurrencyService>();

            return services;
        }

        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = ValidationErrorResponseFactory.Create;
                });

            return services;
        }

        public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}