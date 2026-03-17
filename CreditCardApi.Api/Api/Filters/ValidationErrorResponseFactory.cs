// CreditCardApi.Api/Filters/ValidationErrorResponseFactory.cs
using Microsoft.AspNetCore.Mvc;

namespace CreditCardApi.Api.Filters
{
    public static class ValidationErrorResponseFactory
    {
        // Field-specific friendly messages for JSON parse errors
        private static readonly Dictionary<string, string> FieldMessages = new(StringComparer.OrdinalIgnoreCase)
        {
            { "creditLimit", "Credit limit must be a valid number (e.g. 1000.00)." },
            { "amount",      "Amount must be a valid number (e.g. 49.99)." },
            { "cardId",      "Card ID must be a valid GUID (e.g. 3fa85f64-5717-4562-b3fc-2c963f66afa6)." },
            { "transactionDate", "Transaction date must be a valid date (e.g. 2026-03-17T00:00:00Z)." },
            { "description", "Description must be a valid string." },
            { "currency",    "Currency must be a valid string (e.g. United Arab Emirates-Dirham)." },
        };

        private static string GetFieldMessage(string fieldName, Exception? ex)
        {
            if (ex is System.Text.Json.JsonException)
            {
                if (FieldMessages.TryGetValue(fieldName, out var message))
                    return message;

                return $"'{fieldName}' has an invalid value. Please provide a valid input.";
            }

            return string.Empty;
        }

        public static IActionResult Create(ActionContext context)
        {
            var errors = new Dictionary<string, string[]>();

            foreach (var kvp in context.ModelState)
            {
                if (kvp.Value?.Errors.Count == 0)
                    continue;

                // Normalize key — strip "$." prefix
                var key = kvp.Key
                    .Replace("$.", "")
                    .Replace("$", "");

                // Skip internal binding error
                if (key == "dto")
                    continue;

                // Normalize to camelCase
                var normalizedKey = char.ToLowerInvariant(key[0]) + key.Substring(1);

                var messages = kvp.Value!.Errors.Select(x =>
                {
                    // JSON parse/type/overflow errors — use field-specific message
                    if (x.Exception is System.Text.Json.JsonException)
                        return GetFieldMessage(normalizedKey, x.Exception);

                    // Empty message fallback
                    if (string.IsNullOrEmpty(x.ErrorMessage))
                        return $"'{normalizedKey}' has an invalid value. Please provide a valid input.";

                    // Annotation errors ([Required], [CreditLimit], etc.) — pass through as-is
                    return x.ErrorMessage;
                }).ToArray();

                errors[normalizedKey] = messages;
            }

            return new BadRequestObjectResult(new
            {
                status = 400,
                message = "One or more validation errors occurred.",
                errors
            });
        }
    }
}