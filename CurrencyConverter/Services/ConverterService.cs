
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public class ConverterService
{
    // Переводит сумму из одной валюты в другую.
    public decimal Convert(decimal amount, Currency fromCurrency, Currency toCurrency)
    {
        if (fromCurrency == null || toCurrency == null)
            throw new ArgumentNullException(
                "Не выбрана валюта.");

        if (toCurrency.Rate <= 0)
            throw new InvalidOperationException(
                "Некорректный курс целевой валюты.");

        // Переводим сначала в рубли,
        // затем из рублей в целевую валюту.
        decimal result =
            amount * fromCurrency.Rate / toCurrency.Rate;

        return result;
    }
}
