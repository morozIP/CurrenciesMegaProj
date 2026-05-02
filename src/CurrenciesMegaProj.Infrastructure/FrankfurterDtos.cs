using System.Text.Json.Serialization;

namespace CurrenciesMegaProj.Infrastructure.DTOs;

// No wrapper for currencies list as it returns IDictionary<string, string> directly

public record FrankfurterLatestResponse(
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("base")] string Base,
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("rates")] Dictionary<string, decimal> Rates
);
