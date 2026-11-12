using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using LojaRelacional.Components;
using LojaRelacional.Data;

namespace LojaRelacional.Pages;

public sealed class PaginaInicial : ContentPage
{
    private readonly LojaDatabase _banco;

    public PaginaInicial(LojaDatabase banco)
    {
        _banco = banco;
        Title = "Loja Relacional";

        var coluna = Ui.Coluna();
        coluna.Spacing = 14;
        coluna.Add(Ui.Titulo("Loja Relacional"));
        coluna.Add(Ui.Subtitulo("TDE · Banco de dados relacional · .NET MAUI + SQLite"));

        var instrucoes = new Label
        {
            Text = "Cadastre os clientes e os produtos. Depois registre uma compra e adicione seus itens. " +
                   "O estoque e o total da compra são atualizados automaticamente.",
            FontSize = 15,
            TextColor = Color.FromArgb("#355064"),
            Margin = new Thickness(0, 0, 0, 12)
        };
        coluna.Add(instrucoes);

        var clientes = Ui.Botao("1  Cadastro de clientes");
        var produtos = Ui.Botao("2  Cadastro de produtos");
        var compras = Ui.Botao("3  Compras");
        var itens = Ui.Botao("4  Itens de compras", secundario: true);

        clientes.Clicked += async (_, _) => await Navigation.PushAsync(new PaginaClientes(_banco));
        produtos.Clicked += async (_, _) => await Navigation.PushAsync(new PaginaProdutos(_banco));
        compras.Clicked += async (_, _) => await Navigation.PushAsync(new PaginaCompras(_banco));
        itens.Clicked += async (_, _) => await Navigation.PushAsync(new PaginaItensCompra(_banco));

        coluna.Add(clientes);
        coluna.Add(produtos);
        coluna.Add(compras);
        coluna.Add(itens);
        coluna.Add(new Label
        {
            Text = "4 tabelas · CRUD completo · Relacionamentos · Validação de dados · Banco local",
            FontSize = 12,
            TextColor = Color.FromArgb("#607787"),
            Margin = new Thickness(0, 20)
        });

        Content = Ui.Tela(coluna);
    }
}
