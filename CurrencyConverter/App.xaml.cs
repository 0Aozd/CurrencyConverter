
using CurrencyConverter.Views;

namespace CurrencyConverter;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();

        var navigationPage = new NavigationPage(mainPage)
        {
            BarBackgroundColor = Color.FromArgb("#FFFFFF"),
            BarTextColor = Colors.Black
        };

        MainPage = navigationPage;
    }
}
