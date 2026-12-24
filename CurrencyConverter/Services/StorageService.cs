
using Microsoft.Maui.Storage;
using System.Globalization;

namespace CurrencyConverter.Services;

public class StorageService
{
    // Сохранение всех настроек приложения
    public void SaveSettings(
        string fromCurrency,
        string toCurrency,
        DateTime selectedDate,
        string amount1,
        string amount2)
    {
        Preferences.Set("FromCurrency", fromCurrency);
        Preferences.Set("ToCurrency", toCurrency);

        Preferences.Set(
            "SelectedDate",
            selectedDate.ToString("O",
                CultureInfo.InvariantCulture));

        Preferences.Set("Amount1", amount1);
        Preferences.Set("Amount2", amount2);
    }

    // Получение сохранённых настроек

    public string GetFromCurrency()
    {
        return Preferences.Get("FromCurrency", "USD");
    }

    public string GetToCurrency()
    {
        return Preferences.Get("ToCurrency", "RUB");
    }

    public DateTime GetSelectedDate()
    {
        string savedDate = Preferences.Get(
            "SelectedDate",
            DateTime.Today.ToString("O",
                CultureInfo.InvariantCulture));

        if (DateTime.TryParse(
            savedDate,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out DateTime result))
        {
            return result.Date;
        }

        return DateTime.Today;
    }

    public string GetAmount1()
    {
        return Preferences.Get("Amount1", "100");
    }

    public string GetAmount2()
    {
        return Preferences.Get("Amount2", "");
    }
}
