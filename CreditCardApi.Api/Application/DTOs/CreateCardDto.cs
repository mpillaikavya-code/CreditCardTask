using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CreditCardApi.Application.Converters;
using CreditCardApi.Application.Validators;

namespace CreditCardApi.Application.DTOs
{
    public class CreateCardDto
    {
        [Required(ErrorMessage = "CreditLimit is required.")]
        [CreditLimit]
        public decimal CreditLimit { get; set; }
    }
}