using System.Globalization;
using System.Text.RegularExpressions;
using LojaRelacional.Models;

namespace LojaRelacional.Services;

public static class Validacoes
{
    private static string Texto(string? texto, string campo, int maximo)
    {
        var valor = (texto ?? "").Trim();
        if (valor.Length == 0 || valor.Length > maximo)
            throw new ArgumentException($"{campo}: informe de 1 até {maximo} caracteres.");
        return valor;
    }

    public static Cliente Cliente(int id, string? nome, string? rg, string? telefone)
    {
        var nomeValido = Texto(nome, "Nome", 50);
        rg = (rg ?? "").Trim();
        telefone = (telefone ?? "").Trim();
        if (!Regex.IsMatch(rg, @"^\d{1,10}$", RegexOptions.CultureInvariant) || !long.TryParse(rg, out var rgValor) || rgValor == 0)
            throw new ArgumentException("RG: informe de 1 a 10 dígitos numéricos (sem pontos). ");
        if (!Regex.IsMatch(telefone, @"^\d{10,11}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Telefone: informe DDD + número, com 10 ou 11 dígitos.");
        return new Cliente { CodigoCliente = id, Nome = nomeValido, RG = rgValor, Telefone = telefone };
    }

    public static Produto Produto(int id, string? nome, string? tipo, string? preco, string? estoque)
    {
        var nomeValido = Texto(nome, "Nome do produto", 50);
        var tipoValido = Texto(tipo, "Tipo do produto", 50);
        var centavos = Dinheiro.LerCentavos(preco);
        if (!int.TryParse((estoque ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var qtd) || qtd < 0)
            throw new ArgumentException("Estoque: informe um número inteiro maior ou igual a zero.");
        return new Produto { CodigoProduto = id, NomeProduto = nomeValido, Tipo = tipoValido, PrecoCentavos = centavos, QtdEstoque = qtd };
    }

    public static void Compra(int clienteId, DateTime data)
    {
        if (clienteId <= 0) throw new ArgumentException("Selecione um cliente.");
        if (data.Date > DateTime.Today) throw new ArgumentException("A compra não pode ter data futura.");
        if (data.Date < new DateTime(2000, 1, 1)) throw new ArgumentException("Data de compra inválida.");
    }

    public static int Quantidade(string? quantidade)
    {
        if (!int.TryParse((quantidade ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var valor) || valor <= 0)
            throw new ArgumentException("Quantidade: informe um número inteiro maior que zero.");
        return valor;
    }
}
