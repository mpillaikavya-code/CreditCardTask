using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CreditCardApi.Application.Exceptions;

namespace CreditCardApi.Application.Converters
{
    public class SafeDecimalConverter : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.Number)
                throw new BadRequestException("Invalid value. Please enter a valid decimal number (e.g. 1000.00).");

            if (reader.TryGetDecimal(out decimal value))
                return value;

            throw new BadRequestException("Invalid value. Please enter a valid decimal number (e.g. 1000.00).");
        }

        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }
}