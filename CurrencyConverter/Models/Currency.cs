
using System.Text.Json.Serialization;

namespace CurrencyConverter.Models;

public class Currency
{
    [JsonPropertyName("CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Nominal")]
    public int Nominal { get; set; } = 1;

    [JsonPropertyName("Value")]
    public decimal Value { get; set; }

    // Стоимость одной единицы валюты в рублях
    [JsonIgnore]
    public decimal Rate => Nominal > 0
        ? Value / Nominal
        : 0;
}
