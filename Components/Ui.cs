using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace LojaRelacional.Components;

internal static class Ui
{
    private static readonly Color Azul = Color.FromArgb("#0D2541");
    private static readonly Color Teal = Color.FromArgb("#087E83");
    private static readonly Color Cinza = Color.FromArgb("#4A5E6D");

    public static Label Titulo(string texto) => new()
    {
        Text = texto, FontSize = 26, FontAttributes = FontAttributes.Bold,
        TextColor = Azul, Margin = new Thickness(0, 0, 0, 4)
    };

    public static Label Subtitulo(string texto) => new()
    {
        Text = texto, FontSize = 14, TextColor = Cinza,
        Margin = new Thickness(0, 0, 0, 14)
    };

    public static Label Rotulo(string texto) => new()
    {
        Text = texto, FontSize = 13, FontAttributes = FontAttributes.Bold,
        TextColor = Azul, Margin = new Thickness(0, 6, 0, 0)
    };

    public static Entry Entrada(string exemplo, Keyboard? teclado = null) => new()
    {
        Placeholder = exemplo,
        Keyboard = teclado ?? Keyboard.Default,
        BackgroundColor = Colors.White,
        TextColor = Azul,
        PlaceholderColor = Cinza,
        HeightRequest = 48
    };

    public static Button Botao(string texto, bool secundario = false) => new()
    {
        Text = texto,
        TextColor = Colors.White,
        BackgroundColor = secundario ? Cinza : Teal,
        FontAttributes = FontAttributes.Bold,
        CornerRadius = 10,
        HeightRequest = 46,
        Padding = new Thickness(12, 8)
    };

    public static CollectionView Lista(string textoVazio) => new()
    {
        SelectionMode = SelectionMode.Single,
        HeightRequest = 270,
        BackgroundColor = Colors.White,
        EmptyView = new Label { Text = textoVazio, TextColor = Cinza, Margin = new Thickness(12) },
        ItemTemplate = new DataTemplate(() =>
        {
            var rotulo = new Label
            {
                FontSize = 14, TextColor = Azul, LineBreakMode = LineBreakMode.WordWrap,
                Padding = new Thickness(8, 11)
            };
            rotulo.SetBinding(Label.TextProperty, "Descricao");
            var container = new Border
            {
                Stroke = Color.FromArgb("#D9E3EA"),
                StrokeThickness = 1,
                Margin = new Thickness(0, 0, 0, 5),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
                Content = rotulo
            };
            return container;
        })
    };

    public static Grid LinhaBotoes(Button um, Button dois, Button tres)
    {
        var grade = new Grid
        {
            ColumnSpacing = 8,
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new() { Width = GridLength.Star },
                new() { Width = GridLength.Star },
                new() { Width = GridLength.Star }
            }
        };
        grade.Add(um, 0, 0);
        grade.Add(dois, 1, 0);
        grade.Add(tres, 2, 0);
        return grade;
    }

    public static ScrollView Tela(VerticalStackLayout conteudo) => new()
    {
        BackgroundColor = Color.FromArgb("#F3F7FA"),
        Content = new Grid
        {
            Padding = new Thickness(18, 16),
            Children = { conteudo }
        }
    };

    public static VerticalStackLayout Coluna() => new() { Spacing = 8 };
}
