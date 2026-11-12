using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using LojaRelacional.Data;
using LojaRelacional.Pages;

namespace LojaRelacional;

public class App : Application
{
    private readonly LojaDatabase _banco;

    public App(LojaDatabase banco)
    {
        _banco = banco;
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navigation = new NavigationPage(new PaginaInicial(_banco))
        {
            BarBackgroundColor = Color.FromArgb("#0D2541"),
            BarTextColor = Colors.White
        };
        return new Window(navigation) { Title = "Loja Relacional - TDE" };
    }
}
