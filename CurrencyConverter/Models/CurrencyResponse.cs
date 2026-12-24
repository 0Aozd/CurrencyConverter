
using System.Text.Json.Serialization;

namespace CurrencyConverter.Models;

public class CurrencyResponse
{
    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("PreviousDate")]
    public DateTime PreviousDate { get; set; }

    [JsonPropertyName("PreviousURL")]
    public string? PreviousURL { get; set; }

    [JsonPropertyName("Valute")]
    public Dictionary<string, Currency> Valute { get; set; }
        = new();
}
