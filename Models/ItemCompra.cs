using SQLite;

namespace LojaRelacional.Models;

[Table("ItemCompra")]
public class ItemCompra
{
    [PrimaryKey, AutoIncrement, Column("CodigoItem")]
    public int CodigoItem { get; set; }

    [Column("CodigoProduto"), NotNull]
    public int CodigoProduto { get; set; }

    [Column("CodigoCompra"), NotNull]
    public int CodigoCompra { get; set; }

    [Column("Quantidade"), NotNull]
    public int Quantidade { get; set; }

    [Column("ValorParcial"), NotNull]
    public long ValorParcialCentavos { get; set; }
}
