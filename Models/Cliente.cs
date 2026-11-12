using SQLite;

namespace LojaRelacional.Models;

[Table("Cliente")]
public class Cliente
{
    [PrimaryKey, AutoIncrement, Column("CodigoCliente")]
    public int CodigoCliente { get; set; }

    [Column("Nome"), NotNull, MaxLength(50)]
    public string Nome { get; set; } = "";

    [Column("RG"), NotNull]
    public long RG { get; set; }

    [Column("Telefone"), NotNull, MaxLength(14)]
    public string Telefone { get; set; } = "";

    [Ignore]
    public string Descricao => $"#{CodigoCliente} · {Nome} · RG {RG}";
}
