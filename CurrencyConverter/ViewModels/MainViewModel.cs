
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CurrencyConverter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private CurrencyService _currencyService;
    private ConverterService _converterService;
    private StorageService _storageService;

    // Защита от повторного пересчёта
    private bool _isUpdating;

    // Список загруженных курсов
    private Dictionary<string, Currency> _rates = new();

    public ObservableCollection<Currency> Currencies { get; }
        = new();

    [ObservableProperty]
    private Currency? fromCurrency;

    [ObservableProperty]
    private Currency? toCurrency;

    [ObservableProperty]
    private string amount1 = "100";

    [ObservableProperty]
    private string amount2 = "";

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private string rateMessage = "";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = "";

    public MainViewModel(
        CurrencyService currencyService,
        ConverterService converterService,
        StorageService storageService)
    {
        _currencyService = currencyService;
        _converterService = converterService;
        _storageService = storageService;

        // Восстановление сохранённые настройки
        Amount1 = _storageService.GetAmount1();
        Amount2 = _storageService.GetAmount2();

        SelectedDate = _storageService.GetSelectedDate();
    }

    // Загрузка курсов валют
    [RelayCommand]
    public async Task LoadRatesAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = "";

            var response = await _currencyService
                .GetRatesAsync(SelectedDate);

            _rates = response.Valute;

            // Заполняем список валют
            Currencies.Clear();

            foreach (var currency in _rates.Values
                         .OrderBy(x => x.CharCode))
            {
                Currencies.Add(currency);
            }

            // Восстанавливаем выбранные валюты
            string savedFrom =
                _storageService.GetFromCurrency();

            string savedTo =
                _storageService.GetToCurrency();

            FromCurrency = _rates.TryGetValue(
                savedFrom, out var from)
                    ? from
                    : _rates["USD"];

            ToCurrency = _rates.TryGetValue(
                savedTo, out var to)
                    ? to
                    : _rates["RUB"];

            // Показываем фактическую дату курса
            RateMessage =
                response.Date.Date != SelectedDate.Date
                ? $"Курс найден на {response.Date:dd.MM.yyyy}"
                : $"Курс на {response.Date:dd.MM.yyyy}";

            CalculateFromFirst();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Не удалось загрузить курсы: "
                + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Изменение первой суммы
    partial void OnAmount1Changed(string value)
    {
        if (!_isUpdating)
            CalculateFromFirst();
    }

    // Изменение второй суммы
    partial void OnAmount2Changed(string value)
    {
        if (!_isUpdating)
            CalculateFromSecond();
    }

    // Изменение первой валюты
    partial void OnFromCurrencyChanged(Currency? value)
    {
        CalculateFromFirst();
    }

    // Изменение второй валюты
    partial void OnToCurrencyChanged(Currency? value)
    {
        CalculateFromFirst();
    }

    // Изменение даты
    partial void OnSelectedDateChanged(DateTime value)
    {
        if (value.Date > DateTime.Today)
        {
            SelectedDate = DateTime.Today;
            return;
        }

        SaveSettings();
        _ = LoadRatesAsync();
    }

    // Пересчёт из первого поля во второе
    private void CalculateFromFirst()
    {
        if (_isUpdating ||
            FromCurrency == null ||
            ToCurrency == null)
            return;

        if (!decimal.TryParse(
            Amount1,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
            return;

        try
        {
            decimal result = _converterService.Convert(
                amount,
                FromCurrency,
                ToCurrency);

            _isUpdating = true;

            Amount2 = result.ToString(
                "0.####",
                CultureInfo.CurrentCulture);
        }
        finally
        {
            _isUpdating = false;
        }

        SaveSettings();
    }

    // Пересчёт из второго поля в первое
    private void CalculateFromSecond()
    {
        if (_isUpdating ||
            FromCurrency == null ||
            ToCurrency == null)
            return;

        if (!decimal.TryParse(
            Amount2,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
            return;

        try
        {
            decimal result = _converterService.Convert(
                amount,
                ToCurrency,
                FromCurrency);

            _isUpdating = true;

            Amount1 = result.ToString(
                "0.####",
                CultureInfo.CurrentCulture);
        }
        finally
        {
            _isUpdating = false;
        }

        SaveSettings();
    }

    // Сохранение настроек
    private void SaveSettings()
    {
        _storageService.SaveSettings(
            FromCurrency?.CharCode ?? "USD",
            ToCurrency?.CharCode ?? "RUB",
            SelectedDate,
            Amount1,
            Amount2);
    }
}
