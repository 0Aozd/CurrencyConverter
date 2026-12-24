using CurrencyConverter.Services;
using CurrencyConverter.ViewModels;
using CurrencyConverter.Views;

namespace CurrencyConverter;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<HttpClient>(
            new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20)
            });

        // Сервисы
        builder.Services.AddSingleton<CurrencyService>();
        builder.Services.AddSingleton<ConverterService>();
        builder.Services.AddSingleton<StorageService>();

        // ViewModel
        builder.Services.AddSingleton<MainViewModel>();

        // Страница приложения
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
