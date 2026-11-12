using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using LojaRelacional.Components;
using LojaRelacional.Data;
using LojaRelacional.Models;
using LojaRelacional.Services;

namespace LojaRelacional.Pages;

public sealed class PaginaItensCompra : ContentPage
{
    private readonly LojaDatabase _banco;
    private readonly int _compraInicial;
    private readonly Picker _compra = new() { Title = "Selecione a compra" };
    private readonly Picker _produto = new() { Title = "Selecione o produto" };
    private readonly Entry _quantidade = Ui.Entrada("Quantidade de unidades", Keyboard.Numeric);
    private readonly Label _total = new() { FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#0D2541") };
    private readonly CollectionView _lista = Ui.Lista("Esta compra ainda não tem itens.");
    private readonly Button _salvar = Ui.Botao("Adicionar item");
    private int _itemSelecionado;
    private bool _atualizando;

    public PaginaItensCompra(LojaDatabase banco, int compraInicial = 0)
    {
        _banco = banco;
        _compraInicial = compraInicial;
        Title = "Itens de compra";
        _compra.ItemDisplayBinding = new Binding(nameof(Compra.Descricao));
        _produto.ItemDisplayBinding = new Binding(nameof(Produto.Descricao));

        var novo = Ui.Botao("Novo", true);
        var excluir = Ui.Botao("Excluir", true);
        _salvar.Clicked += async (_, _) => await SalvarAsync();
        novo.Clicked += (_, _) => LimparItem();
        excluir.Clicked += async (_, _) => await ExcluirAsync();

        _compra.SelectedIndexChanged += async (_, _) =>
        {
            if (_atualizando) return;
            try { LimparItem(); await CarregarItensAsync(); }
            catch (Exception ex) { await MostrarErroAsync(ex); }
        };

        _lista.SelectionChanged += (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is not ItemExibicao exibicao) return;
            _itemSelecionado = exibicao.Item.CodigoItem;
            _produto.SelectedItem = (_produto.ItemsSource as IEnumerable<Produto>)?
                .FirstOrDefault(p => p.CodigoProduto == exibicao.Item.CodigoProduto);
            _quantidade.Text = exibicao.Item.Quantidade.ToString();
            _salvar.Text = "Alterar item";
        };

        var conteudo = Ui.Coluna();
        conteudo.Add(Ui.Titulo("Itens da compra"));
        conteudo.Add(Ui.Subtitulo("O subtotal, o total e o estoque são controlados pelo banco de dados."));
        conteudo.Add(Ui.Rotulo("Compra"));
        conteudo.Add(_compra);
        conteudo.Add(_total);
        conteudo.Add(Ui.Rotulo("Produto"));
        conteudo.Add(_produto);
        conteudo.Add(Ui.Rotulo("Quantidade"));
        conteudo.Add(_quantidade);
        conteudo.Add(Ui.LinhaBotoes(_salvar, novo, excluir));
        conteudo.Add(Ui.Rotulo("Itens cadastrados"));
        conteudo.Add(_lista);
        Content = Ui.Tela(conteudo);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await CarregarDadosAsync(); }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task CarregarDadosAsync()
    {
        int compraAnterior = (_compra.SelectedItem as Compra)?.CodigoCompra ?? _compraInicial;
        int produtoAnterior = (_produto.SelectedItem as Produto)?.CodigoProduto ?? 0;
        _atualizando = true;
        try
        {
            var compras = await _banco.ListarComprasAsync();
            var produtos = await _banco.ListarProdutosAsync();
            _compra.ItemsSource = compras;
            _produto.ItemsSource = produtos;
            _compra.SelectedItem = compras.FirstOrDefault(c => c.CodigoCompra == compraAnterior);
            _produto.SelectedItem = produtos.FirstOrDefault(p => p.CodigoProduto == produtoAnterior);
        }
        finally { _atualizando = false; }
        await CarregarItensAsync();
    }

    private async Task CarregarItensAsync()
    {
        if (_compra.SelectedItem is not Compra compra)
        {
            _lista.ItemsSource = new List<ItemExibicao>();
            _total.Text = "Total: —";
            return;
        }
        var compras = await _banco.ListarComprasAsync();
        var compraAtual = compras.FirstOrDefault(c => c.CodigoCompra == compra.CodigoCompra);
        _total.Text = compraAtual is null ? "Total: —" : $"Total: {Dinheiro.Formatar(compraAtual.ValorTotalCentavos)}";
        var produtos = await _banco.ListarProdutosAsync();
        var itens = await _banco.ListarItensAsync(compra.CodigoCompra);
        _lista.ItemsSource = itens.Select(i => new ItemExibicao
        {
            Item = i,
            NomeProduto = produtos.FirstOrDefault(p => p.CodigoProduto == i.CodigoProduto)?.NomeProduto ?? "Produto não encontrado"
        }).ToList();
    }

    private async Task SalvarAsync()
    {
        try
        {
            if (_compra.SelectedItem is not Compra compra) throw new ArgumentException("Selecione uma compra.");
            if (_produto.SelectedItem is not Produto produto) throw new ArgumentException("Selecione um produto.");
            var quantidade = Validacoes.Quantidade(_quantidade.Text);
            if (_itemSelecionado == 0)
                await _banco.AdicionarItemAsync(compra.CodigoCompra, produto.CodigoProduto, quantidade);
            else
                await _banco.AlterarItemAsync(_itemSelecionado, produto.CodigoProduto, quantidade);
            LimparItem();
            await CarregarDadosAsync();
            await DisplayAlertAsync("Sucesso", "Item salvo e estoque atualizado.", "OK");
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task ExcluirAsync()
    {
        if (_itemSelecionado <= 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione um item na lista.", "OK");
            return;
        }
        if (!await DisplayAlertAsync("Confirmar exclusão", "Excluir este item e devolver sua quantidade ao estoque?", "Excluir", "Cancelar")) return;
        try
        {
            await _banco.ExcluirItemAsync(_itemSelecionado);
            LimparItem();
            await CarregarDadosAsync();
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private void LimparItem()
    {
        _itemSelecionado = 0;
        _lista.SelectedItem = null;
        _produto.SelectedItem = null;
        _quantidade.Text = "";
        _salvar.Text = "Adicionar item";
    }

    private Task MostrarErroAsync(Exception ex) => DisplayAlertAsync("Atenção", ex.Message, "OK");
}
