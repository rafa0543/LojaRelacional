using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using LojaRelacional.Components;
using LojaRelacional.Data;
using LojaRelacional.Models;
using LojaRelacional.Services;

namespace LojaRelacional.Pages;

public sealed class PaginaClientes : ContentPage
{
    private readonly LojaDatabase _banco;
    private readonly Entry _nome = Ui.Entrada("Nome completo (máx. 50 caracteres)");
    private readonly Entry _rg = Ui.Entrada("RG: somente números", Keyboard.Numeric);
    private readonly Entry _telefone = Ui.Entrada("DDD + telefone, somente números", Keyboard.Telephone);
    private readonly CollectionView _lista = Ui.Lista("Nenhum cliente cadastrado.");
    private int _idSelecionado;

    public PaginaClientes(LojaDatabase banco)
    {
        _banco = banco;
        Title = "Clientes";

        var salvar = Ui.Botao("Salvar");
        var novo = Ui.Botao("Novo", true);
        var excluir = Ui.Botao("Excluir", true);
        salvar.Clicked += async (_, _) => await SalvarAsync();
        novo.Clicked += (_, _) => Limpar();
        excluir.Clicked += async (_, _) => await ExcluirAsync();

        _lista.SelectionChanged += (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is not Cliente cliente) return;
            _idSelecionado = cliente.CodigoCliente;
            _nome.Text = cliente.Nome;
            _rg.Text = cliente.RG.ToString();
            _telefone.Text = cliente.Telefone;
        };

        var conteudo = Ui.Coluna();
        conteudo.Add(Ui.Titulo("Cadastro de clientes"));
        conteudo.Add(Ui.Subtitulo("Selecione um cliente na lista para editar ou excluir."));
        conteudo.Add(Ui.Rotulo("Nome"));
        conteudo.Add(_nome);
        conteudo.Add(Ui.Rotulo("RG"));
        conteudo.Add(_rg);
        conteudo.Add(Ui.Rotulo("Telefone"));
        conteudo.Add(_telefone);
        conteudo.Add(Ui.LinhaBotoes(salvar, novo, excluir));
        conteudo.Add(Ui.Rotulo("Clientes cadastrados"));
        conteudo.Add(_lista);
        Content = Ui.Tela(conteudo);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await CarregarAsync(); }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task CarregarAsync() => _lista.ItemsSource = await _banco.ListarClientesAsync();

    private async Task SalvarAsync()
    {
        try
        {
            var cliente = Validacoes.Cliente(_idSelecionado, _nome.Text, _rg.Text, _telefone.Text);
            await _banco.SalvarClienteAsync(cliente);
            Limpar();
            await CarregarAsync();
            await DisplayAlertAsync("Sucesso", "Cliente salvo com sucesso.", "OK");
        }
        catch (Exception ex) { await MostrarErroAsync(ex); }
    }

    private async Task ExcluirAsync()
    {
        if (_idSelecionado <= 0)
        {
            await DisplayAlertAsync("Atenção", "Selecione um cliente na lista.", "OK");
            return;
        }
        if (!await DisplayAlertAsync("Confirmar exclusão", "Excluir este cliente?", "Excluir", "Cancelar")) return;
        try
        {
            await _banco.ExcluirClienteAsync(_idSelecionado);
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
        _rg.Text = "";
        _telefone.Text = "";
    }

    private Task MostrarErroAsync(Exception ex) => DisplayAlertAsync("Atenção", ex.Message, "OK");
}
