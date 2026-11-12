using System.Globalization;
using LojaRelacional.Models;
using LojaRelacional.Services;
using Microsoft.Maui.Storage;
using SQLite;

namespace LojaRelacional.Data;

/// <summary>
/// Repositório SQLite: regras relacionais e alterações de estoque/transações ficam centralizadas aqui.
/// </summary>
public sealed class LojaDatabase
{
    private readonly SQLiteAsyncConnection _db;
    private readonly object _cadeado = new();
    private Task? _inicializacao;

    public LojaDatabase()
    {
        var arquivo = Path.Combine(FileSystem.AppDataDirectory, "loja_relacional.db3");
        _db = new SQLiteAsyncConnection(arquivo,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);
    }

    public Task InicializarAsync()
    {
        lock (_cadeado)
            return _inicializacao ??= CriarBancoAsync();
    }

    private async Task CriarBancoAsync()
    {
        using var recurso = await FileSystem.OpenAppPackageFileAsync("esquema.sql");
        using var leitor = new StreamReader(recurso);
        var sql = await leitor.ReadToEndAsync();

        foreach (var comando in sql.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            await _db.ExecuteAsync(comando);
    }

    public async Task<List<Cliente>> ListarClientesAsync()
    {
        await InicializarAsync();
        return await _db.Table<Cliente>().OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<List<Produto>> ListarProdutosAsync()
    {
        await InicializarAsync();
        return await _db.Table<Produto>().OrderBy(p => p.NomeProduto).ToListAsync();
    }

    public async Task<List<Compra>> ListarComprasAsync()
    {
        await InicializarAsync();
        return await _db.Table<Compra>().OrderByDescending(c => c.CodigoCompra).ToListAsync();
    }

    public async Task<List<ItemCompra>> ListarItensAsync(int compraId)
    {
        await InicializarAsync();
        return await _db.Table<ItemCompra>().Where(i => i.CodigoCompra == compraId).ToListAsync();
    }

    public async Task SalvarClienteAsync(Cliente cliente)
    {
        // A validação sintática já ocorreu na página; aqui validamos também unicidade e existência.
        await InicializarAsync();
        var duplicados = await _db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Cliente WHERE RG = ? AND CodigoCliente <> ?", cliente.RG, cliente.CodigoCliente);
        if (duplicados > 0) throw new ArgumentException("Esse RG já pertence a outro cliente.");

        if (cliente.CodigoCliente == 0)
            await _db.InsertAsync(cliente);
        else
        {
            var atualizados = await _db.UpdateAsync(cliente);
            if (atualizados == 0) throw new ArgumentException("Cliente não encontrado para alteração.");
        }
    }

    public async Task ExcluirClienteAsync(int id)
    {
        if (id <= 0) throw new ArgumentException("Selecione um cliente para excluir.");
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            if (conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Compra WHERE CodigoCliente=?", id) > 0)
                throw new ArgumentException("Não é possível excluir: existem compras vinculadas a esse cliente.");
            if (conn.Execute("DELETE FROM Cliente WHERE CodigoCliente=?", id) == 0)
                throw new ArgumentException("Cliente não encontrado.");
        });
    }

    public async Task SalvarProdutoAsync(Produto produto)
    {
        await InicializarAsync();
        if (produto.CodigoProduto == 0)
            await _db.InsertAsync(produto);
        else
        {
            if (await _db.UpdateAsync(produto) == 0)
                throw new ArgumentException("Produto não encontrado para alteração.");
        }
    }

    public async Task ExcluirProdutoAsync(int id)
    {
        if (id <= 0) throw new ArgumentException("Selecione um produto para excluir.");
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            if (conn.ExecuteScalar<int>("SELECT COUNT(*) FROM ItemCompra WHERE CodigoProduto=?", id) > 0)
                throw new ArgumentException("Não é possível excluir: o produto faz parte de uma compra.");
            if (conn.Execute("DELETE FROM Produto WHERE CodigoProduto=?", id) == 0)
                throw new ArgumentException("Produto não encontrado.");
        });
    }

    public async Task SalvarCompraAsync(int compraId, int clienteId, DateTime data)
    {
        Validacoes.Compra(clienteId, data);
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            if (conn.Find<Cliente>(clienteId) is null)
                throw new ArgumentException("Cliente não encontrado.");
            var iso = data.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (compraId == 0)
            {
                conn.Insert(new Compra
                {
                    CodigoCliente = clienteId,
                    DataCompraIso = iso,
                    ValorTotalCentavos = 0
                });
            }
            else
            {
                var compra = conn.Find<Compra>(compraId)
                    ?? throw new ArgumentException("Compra não encontrada.");
                compra.CodigoCliente = clienteId;
                compra.DataCompraIso = iso;
                conn.Update(compra);
            }
        });
    }

    public async Task ExcluirCompraAsync(int compraId)
    {
        if (compraId <= 0) throw new ArgumentException("Selecione uma compra.");
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            var compra = conn.Find<Compra>(compraId)
                ?? throw new ArgumentException("Compra não encontrada.");
            var itens = conn.Table<ItemCompra>().Where(i => i.CodigoCompra == compraId).ToList();
            foreach (var item in itens)
            {
                var produto = conn.Find<Produto>(item.CodigoProduto)
                    ?? throw new ArgumentException("Um produto dessa compra não foi encontrado.");
                produto.QtdEstoque = checked(produto.QtdEstoque + item.Quantidade);
                conn.Update(produto);
            }
            conn.Execute("DELETE FROM ItemCompra WHERE CodigoCompra=?", compraId);
            conn.Delete(compra);
        });
    }

    public async Task AdicionarItemAsync(int compraId, int produtoId, int quantidade)
    {
        ValidarIdsEQuantidade(compraId, produtoId, quantidade);
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            GarantirCompra(conn, compraId);
            var produto = ObterProduto(conn, produtoId);
            GarantirNaoDuplicado(conn, compraId, produtoId, 0);
            if (produto.QtdEstoque < quantidade)
                throw new ArgumentException($"Estoque insuficiente. Disponível: {produto.QtdEstoque} un.");
            var subtotal = checked(produto.PrecoCentavos * quantidade);
            produto.QtdEstoque -= quantidade;
            conn.Update(produto);
            conn.Insert(new ItemCompra
            {
                CodigoCompra = compraId,
                CodigoProduto = produtoId,
                Quantidade = quantidade,
                ValorParcialCentavos = subtotal
            });
            RecalcularTotal(conn, compraId);
        });
    }

    public async Task AlterarItemAsync(int itemId, int produtoId, int quantidade)
    {
        if (itemId <= 0) throw new ArgumentException("Selecione um item para editar.");
        ValidarIdsEQuantidade(1, produtoId, quantidade);
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            var item = conn.Find<ItemCompra>(itemId)
                ?? throw new ArgumentException("Item não encontrado.");
            GarantirNaoDuplicado(conn, item.CodigoCompra, produtoId, itemId);

            // Estorno antes de trocar quantidade ou produto, na mesma transação.
            var anterior = ObterProduto(conn, item.CodigoProduto);
            anterior.QtdEstoque = checked(anterior.QtdEstoque + item.Quantidade);
            conn.Update(anterior);

            var novo = ObterProduto(conn, produtoId);
            if (novo.QtdEstoque < quantidade)
                throw new ArgumentException($"Estoque insuficiente. Disponível: {novo.QtdEstoque} un.");
            novo.QtdEstoque -= quantidade;
            conn.Update(novo);

            item.CodigoProduto = produtoId;
            item.Quantidade = quantidade;
            item.ValorParcialCentavos = checked(novo.PrecoCentavos * quantidade);
            conn.Update(item);
            RecalcularTotal(conn, item.CodigoCompra);
        });
    }

    public async Task ExcluirItemAsync(int itemId)
    {
        if (itemId <= 0) throw new ArgumentException("Selecione um item para excluir.");
        await InicializarAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            var item = conn.Find<ItemCompra>(itemId)
                ?? throw new ArgumentException("Item não encontrado.");
            var produto = ObterProduto(conn, item.CodigoProduto);
            produto.QtdEstoque = checked(produto.QtdEstoque + item.Quantidade);
            conn.Update(produto);
            conn.Delete(item);
            RecalcularTotal(conn, item.CodigoCompra);
        });
    }

    private static void ValidarIdsEQuantidade(int compraId, int produtoId, int quantidade)
    {
        if (compraId <= 0) throw new ArgumentException("Selecione uma compra.");
        if (produtoId <= 0) throw new ArgumentException("Selecione um produto.");
        if (quantidade <= 0) throw new ArgumentException("A quantidade deve ser maior que zero.");
    }

    private static void GarantirCompra(SQLiteConnection conn, int compraId)
    {
        if (conn.Find<Compra>(compraId) is null)
            throw new ArgumentException("Compra não encontrada.");
    }

    private static Produto ObterProduto(SQLiteConnection conn, int produtoId) =>
        conn.Find<Produto>(produtoId) ?? throw new ArgumentException("Produto não encontrado.");

    private static void GarantirNaoDuplicado(SQLiteConnection conn, int compraId, int produtoId, int itemIgnorado)
    {
        if (conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM ItemCompra WHERE CodigoCompra=? AND CodigoProduto=? AND CodigoItem<>?",
            compraId, produtoId, itemIgnorado) > 0)
            throw new ArgumentException("Esse produto já está na compra. Edite a quantidade do item existente.");
    }

    private static void RecalcularTotal(SQLiteConnection conn, int compraId)
    {
        // O total é derivado dos itens, nunca digitado manualmente.
        var total = conn.ExecuteScalar<long>(
            "SELECT COALESCE(SUM(ValorParcial),0) FROM ItemCompra WHERE CodigoCompra=?", compraId);
        conn.Execute("UPDATE Compra SET ValorTotal=? WHERE CodigoCompra=?", total, compraId);
    }
}
