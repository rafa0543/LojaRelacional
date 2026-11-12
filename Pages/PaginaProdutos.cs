using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using LojaRelacional.Components;
using LojaRelacional.Data;
using LojaRelacional.Models;
using LojaRelacional.Services;

namespace LojaRelacional.Pages;

public sealed class PaginaProdutos : ContentPage
{
    private readonly LojaDatabase _banco;
    private readonly Entry _nome = Ui.Entrada("Nome do produto (máx. 50)");
    private readonly Entry _tipo = Ui.Entrada("Categoria / tipo (máx. 50)");
    private readonly Entry _preco = Ui.Entrada("Ex.: 29,90", Keyboard.Numeric);
    private readonly Entry _estoque = Ui.Entrada("Unidades disponíveis", Keyboard.Numeric);
    private readonly CollectionView _lista = Ui.Lista("Nenhum produto cadastrado.");
    private int _idSelecionado;

    public PaginaProdutos(LojaDatabase banco)
    {
        _banco = banco;
        Title = "Produtos";

        var salvar = Ui.Botao("Salvar");
        var novo = Ui.Botao("Novo", true);
        var excluir = Ui.Botao("Excluir", true);
        salvar.Clicked += async (_, _) => await SalvarAsync();
        novo.Clicked += (_, _) => Limpar();
        excluir.Clicked += async (_, _) => await ExcluirAsync();

        _lista.SelectionChanged += (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is not Produto p) return;
            _idSelecionado = p.CodigoProduto;
            _nome.Text = p.NomeProduto;
            _tipo.Text = p.Tipo;
            _preco.Text = (p.PrecoCentavos / 100m).ToString("0.00", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            _estoque.Text = p.QtdEstoque.ToString();
        };

        var conteudo = Ui.Coluna();
        conteudo.Add(Ui.Titulo("Cadastro de produtos"));
        conteudo.Add(Ui.Subtitulo("Preço em reais; estoque em unidades. Não são permitidos valores negativos."));
        conteudo.Add(Ui.Rotulo("Nome do produto"));
        conteudo.Add(_nome);
        conteudo.Add(Ui.Rotulo("Tipo"));
        conteudo.Add(_tipo);
        conteudo.Add(Ui.Rotulo("Preço (R$)"));
        conteudo.Add(_preco);
        conteudo.Add(Ui.Rotulo("Quantidade em estoque"));
        conteudo.Add(_estoque);
        conteudo.Add(Ui.LinhaBotoes(salvar, novo, excluir));
        conteudo.Add(Ui.Rotulo("Produtos cadastrados"));
        conteudo.Add(_lista);
        Content = Ui.Tela(conteudo);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await CarregarAsync(); }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task CarregarAsync() => _lista.ItemsSource = await _banco.ListarProdutosAsync();

    private async Task SalvarAsync()
    {
        try
        {
            var produto = Validacoes.Produto(_idSelecionado, _nome.Text, _tipo.Text, _preco.Text, _estoque.Text);
            await _banco.SalvarProdutoAsync(produto);
            Limpar();
            await CarregarAsync();
            await DisplayAlertAsync("Sucesso", "Produto salvo com sucesso.", "OK");
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task ExcluirAsync()
    {
        if (_idSelecionado <= 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione um produto na lista.", "OK");
            return;
        }
        if (!await DisplayAlertAsync("Confirmar exclusão", "Excluir este produto?", "Excluir", "Cancelar")) return;
        try
        {
            await _banco.ExcluirProdutoAsync(_idSelecionado);
            Limpar();
            await CarregarAsync();
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private void Limpar()
    {
        _idSelecionado = 0;
        _lista.SelectedItem = null;
        _nome.Text = "";
        _tipo.Text = "";
        _preco.Text = "";
        _estoque.Text = "";
    }

    private Task MostrarErroAsync(Exception ex) => DisplayAlertAsync("Atenção", ex.Message, "OK");
}
