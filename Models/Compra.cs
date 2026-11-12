using SQLite;
using LojaRelacional.Services;
using System.Globalization;

namespace LojaRelacional.Models;

[Table("Compra")]
public class Compra
{
    [PrimaryKey, AutoIncrement, Column("CodigoCompra")]
    public int CodigoCompra { get; set; }

    // Persistida como DATE ISO (yyyy-MM-dd), para independência de fuso horário.
    [Column("DataCompra"), NotNull]
    public string DataCompraIso { get; set; } = "";

    [Column("ValorTotal"), NotNull]
    public long ValorTotalCentavos { get; set; }

    [Column("CodigoCliente"), NotNull]
    public int CodigoCliente { get; set; }

    [Ignore]
    public DateTime DataCompra => DateTime.ParseExact(DataCompraIso, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Ignore]
    public string Descricao => $"Compra #{CodigoCompra} · {DataCompra:dd/MM/yyyy} · {Dinheiro.Formatar(ValorTotalCentavos)}";
}
