using LojaRelacional.Services;

namespace LojaRelacional.Models;

public sealed class CompraExibicao
{
    public required Compra Compra { get; init; }
    public required string NomeCliente { get; init; }
    public string Descricao => $"#{Compra.CodigoCompra} · {Compra.DataCompra:dd/MM/yyyy} · {NomeCliente}\nTotal: {Dinheiro.Formatar(Compra.ValorTotalCentavos)}";
}

public sealed class ItemExibicao
{
    public required ItemCompra Item { get; init; }
    public required string NomeProduto { get; init; }
    public string Descricao => $"#{Item.CodigoItem} · {NomeProduto} · {Item.Quantidade} un.\nSubtotal: {Dinheiro.Formatar(Item.ValorParcialCentavos)}";
}
