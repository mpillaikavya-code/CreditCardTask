// CreateTransactionDto.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CreditCardApi.Application.Converters;

namespace CreditCardApi.Application.DTOs
{
    public class CreateTransactionDto
    {
        [Required(ErrorMessage = "CardId is required.")]
        public Guid CardId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [MinLength(1, ErrorMessage = "Description cannot be empty.")]
        [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Transaction date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime TransactionDate { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(typeof(decimal), "0.01", "1000000.00", ErrorMessage = "Amount must be between 0.01 and 1,000,000.00")]
        [JsonConverter(typeof(SafeDecimalConverter))]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Currency is required.")]
        [MinLength(2, ErrorMessage = "Currency must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Currency cannot exceed 100 characters.")]
        public string Currency { get; set; } = string.Empty;
    }
}