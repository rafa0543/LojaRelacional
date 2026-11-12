using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using LojaRelacional.Components;
using LojaRelacional.Data;
using LojaRelacional.Models;

namespace LojaRelacional.Pages;

public sealed class PaginaCompras : ContentPage
{
    private readonly LojaDatabase _banco;
    private readonly Picker _cliente = new() { Title = "Selecione um cliente" };
    private readonly DatePicker _data = new() { Date = DateTime.Today, MaximumDate = DateTime.Today, Format = "dd/MM/yyyy" };
    private readonly CollectionView _lista = Ui.Lista("Nenhuma compra cadastrada.");
    private int _idSelecionado;

    public PaginaCompras(LojaDatabase banco)
    {
        _banco = banco;
        Title = "Compras";
        _cliente.ItemDisplayBinding = new Binding(nameof(Cliente.Descricao));

        var salvar = Ui.Botao("Salvar");
        var novo = Ui.Botao("Nova", true);
        var excluir = Ui.Botao("Excluir", true);
        var gerir = Ui.Botao("Gerenciar itens da compra");
        salvar.Clicked += async (_, _) => await SalvarAsync();
        novo.Clicked += (_, _) => Limpar();
        excluir.Clicked += async (_, _) => await ExcluirAsync();
        gerir.Clicked += async (_, _) => await AbrirItensAsync();

        _lista.SelectionChanged += (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is not CompraExibicao resumo) return;
            _idSelecionado = resumo.Compra.CodigoCompra;
            _data.Date = resumo.Compra.DataCompra;
            _cliente.SelectedItem = (_cliente.ItemsSource as IEnumerable<Cliente>)?
                .FirstOrDefault(c => c.CodigoCliente == resumo.Compra.CodigoCliente);
        };

        var conteudo = Ui.Coluna();
        conteudo.Add(Ui.Titulo("Compras"));
        conteudo.Add(Ui.Subtitulo("Crie uma compra, selecione-a na lista e acesse seus itens."));
        conteudo.Add(Ui.Rotulo("Cliente"));
        conteudo.Add(_cliente);
        conteudo.Add(Ui.Rotulo("Data da compra"));
        conteudo.Add(_data);
        conteudo.Add(Ui.LinhaBotoes(salvar, novo, excluir));
        conteudo.Add(gerir);
        conteudo.Add(Ui.Rotulo("Histórico de compras"));
        conteudo.Add(_lista);
        Content = Ui.Tela(conteudo);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await CarregarAsync(); }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task CarregarAsync()
    {
        var clienteId = (_cliente.SelectedItem as Cliente)?.CodigoCliente ?? 0;
        var clientes = await _banco.ListarClientesAsync();
        _cliente.ItemsSource = clientes;
        _cliente.SelectedItem = clientes.FirstOrDefault(c => c.CodigoCliente == clienteId);
        var compras = await _banco.ListarComprasAsync();
        _lista.ItemsSource = compras.Select(c => new CompraExibicao
        {
            Compra = c,
            NomeCliente = clientes.FirstOrDefault(cli => cli.CodigoCliente == c.CodigoCliente)?.Nome ?? "Cliente não encontrado"
        }).ToList();
    }

    private async Task SalvarAsync()
    {
        try
        {
            if (_cliente.SelectedItem is not Cliente cliente)
                throw new ArgumentException("Selecione um cliente para registrar a compra.");
            await _banco.SalvarCompraAsync(_idSelecionado, cliente.CodigoCliente,
                _data.Date ?? throw new ArgumentException("Selecione a data da compra."));
            Limpar();
            await CarregarAsync();
            await DisplayAlertAsync("Sucesso", "Compra salva. Selecione-a para gerenciar os itens.", "OK");
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task ExcluirAsync()
    {
        if (_idSelecionado <= 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione uma compra na lista.", "OK");
            return;
        }
        if (!await DisplayAlertAsync("Confirmar exclusão",
            "Excluir esta compra e todos seus itens? O estoque será devolvido.", "Excluir", "Cancelar")) return;
        try
        {
            await _banco.ExcluirCompraAsync(_idSelecionado);
            Limpar();
            await CarregarAsync();
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task AbrirItensAsync()
    {
        if (_idSelecionado <= 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione uma compra na lista antes de gerenciar os itens.", "OK");
            return;
        }
        await Navigation.PushAsync(new PaginaItensCompra(_banco, _idSelecionado));
    }

    private void Limpar()
    {
        _idSelecionado = 0;
        _lista.SelectedItem = null;
        _cliente.SelectedItem = null;
        _data.Date = DateTime.Today;
    }

    private Task MostrarErroAsync(Exception ex) => DisplayAlertAsync("Atenção", ex.Message, "OK");
}
