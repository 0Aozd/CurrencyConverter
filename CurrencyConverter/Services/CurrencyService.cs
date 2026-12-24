
using System.Net;
using System.Text.Json;
using System.Globalization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CurrencyResponse> GetRatesAsync(DateTime selectedDate)
    {
        DateTime date = selectedDate.Date;

        for (int i = 0; i < 366; i++)
        {
            string url = date == DateTime.Today
                ? "https://www.cbr-xml-daily.ru/daily_json.js"
                : $"https://www.cbr-xml-daily.ru/archive/{date.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)}/daily_json.js";

            using var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                date = date.AddDays(-1);
                continue;
            }

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<CurrencyResponse>(
                json, JsonOptions);

            if (result == null || result.Valute == null || result.Valute.Count == 0)
                throw new Exception("Не удалось обработать данные сервера.");

            result.Valute["RUB"] = new Currency
            {
                CharCode = "RUB",
                Name = "Российский рубль",
                Nominal = 1,
                Value = 1
            };

            return result;
        }

        throw new Exception("Не удалось найти курсы валют за последний год.");
    }
}
