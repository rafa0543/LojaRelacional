using SQLite;
using LojaRelacional.Services;

namespace LojaRelacional.Models;

[Table("Produto")]
public class Produto
{
    [PrimaryKey, AutoIncrement, Column("CodigoProduto")]
    public int CodigoProduto { get; set; }

    [Column("NomeProduto"), NotNull, MaxLength(50)]
    public string NomeProduto { get; set; } = "";

    [Column("Tipo"), NotNull, MaxLength(50)]
    public string Tipo { get; set; } = "";

    // SQLite não possui tipo MONEY nativo: valores monetários ficam em centavos.
    [Column("Preco"), NotNull]
    public long PrecoCentavos { get; set; }

    [Column("QtdEstoque"), NotNull]
    public int QtdEstoque { get; set; }

    [Ignore]
    public string Descricao => $"#{CodigoProduto} · {NomeProduto} · {Dinheiro.Formatar(PrecoCentavos)} · Estoque: {QtdEstoque}";
}
