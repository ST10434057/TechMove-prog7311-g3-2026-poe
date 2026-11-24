using System.Text.Json.Serialization;

namespace TechMove.Api.Services.Currency;

public class CurrencyResponseDto
{
    [JsonPropertyName("base")]
    public string Base { get; set; } = string.Empty;

    [JsonPropertyName("rates")]
    public Dictionary<string, decimal> Rates { get; set; } = new();
}
