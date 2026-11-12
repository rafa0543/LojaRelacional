"""Testes do modelo SQLite; não executam/compilam a camada C# .NET MAUI."""
from pathlib import Path
import sqlite3
import unittest

SQL_PATH = Path(__file__).resolve().parents[1] / "Resources" / "Raw" / "esquema.sql"

class TestarEsquema(unittest.TestCase):
    def setUp(self):
        self.conn = sqlite3.connect(":memory:")
        self.conn.executescript(SQL_PATH.read_text(encoding="utf8"))
        self.assertEqual(self.conn.execute("PRAGMA foreign_keys").fetchone()[0], 1)

    def tearDown(self):
        self.conn.close()

    def preparar(self):
        self.conn.execute("INSERT INTO Cliente(Nome,RG,Telefone) VALUES (?,?,?)", ("Cliente Exemplo", 123456789, "54999999999"))
        self.conn.execute("INSERT INTO Produto(NomeProduto,Tipo,Preco,QtdEstoque) VALUES (?,?,?,?)", ("Caderno", "Papelaria", 1550, 10))
        self.conn.execute("INSERT INTO Produto(NomeProduto,Tipo,Preco,QtdEstoque) VALUES (?,?,?,?)", ("Caneta", "Papelaria", 300, 20))
        self.conn.execute("INSERT INTO Compra(DataCompra,ValorTotal,CodigoCliente) VALUES (?,?,?)", ("2026-11-11", 0, 1))

    def test_quatro_tabelas_e_chaves_estrangeiras(self):
        tabelas = {r[0] for r in self.conn.execute("SELECT name FROM sqlite_master WHERE type='table'")}
        self.assertTrue({"Cliente", "Produto", "Compra", "ItemCompra"}.issubset(tabelas))
        self.assertEqual(len(list(self.conn.execute("PRAGMA foreign_key_list(ItemCompra)"))), 2)
        self.assertEqual(len(list(self.conn.execute("PRAGMA foreign_key_list(Compra)"))), 1)

    def test_validacoes_estruturais(self):
        self.preparar()
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("INSERT INTO Cliente(Nome,RG,Telefone) VALUES (?,?,?)", ("Duplicado", 123456789, "54988888888"))
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("INSERT INTO Produto(NomeProduto,Tipo,Preco,QtdEstoque) VALUES (?,?,?,?)", ("Inválido", "Tipo", -1, 3))
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (?,?,?,?)", (1, 999, 2, 3100))
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (?,?,?,?)", (1, 1, 0, 0))

    def test_crud_todas_tabelas_e_integridade(self):
        self.preparar()
        self.conn.execute("UPDATE Cliente SET Nome=? WHERE CodigoCliente=?", ("Cliente Editado", 1))
        self.conn.execute("UPDATE Produto SET Tipo=? WHERE CodigoProduto=?", ("Escolar", 1))
        self.conn.execute("UPDATE Compra SET DataCompra=? WHERE CodigoCompra=?", ("2026-11-10", 1))
        self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (?,?,?,?)", (1, 1, 2, 3100))
        self.conn.execute("UPDATE ItemCompra SET Quantidade=?, ValorParcial=? WHERE CodigoItem=?", (1, 1550, 1))
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("DELETE FROM Cliente WHERE CodigoCliente=1")
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("DELETE FROM Produto WHERE CodigoProduto=1")
        self.conn.execute("DELETE FROM ItemCompra WHERE CodigoItem=1")
        self.conn.execute("DELETE FROM Compra WHERE CodigoCompra=1")
        self.conn.execute("DELETE FROM Cliente WHERE CodigoCliente=1")
        self.conn.execute("DELETE FROM Produto WHERE CodigoProduto=1")
        self.assertEqual(self.conn.execute("SELECT COUNT(*) FROM Cliente").fetchone()[0], 0)
        self.assertEqual(self.conn.execute("SELECT COUNT(*) FROM Produto").fetchone()[0], 1)

    def test_valores_totais_em_centavos(self):
        self.preparar()
        self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (1,1,2,3100)")
        self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (2,1,3,900)")
        self.conn.execute("UPDATE Compra SET ValorTotal=(SELECT SUM(ValorParcial) FROM ItemCompra WHERE CodigoCompra=1) WHERE CodigoCompra=1")
        self.assertEqual(self.conn.execute("SELECT ValorTotal FROM Compra WHERE CodigoCompra=1").fetchone()[0], 4000)
        with self.assertRaises(sqlite3.IntegrityError):
            self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (1,1,1,1550)")

    def test_exclusao_em_cascata_de_itens(self):
        self.preparar()
        self.conn.execute("INSERT INTO ItemCompra(CodigoProduto,CodigoCompra,Quantidade,ValorParcial) VALUES (1,1,1,1550)")
        self.conn.execute("DELETE FROM Compra WHERE CodigoCompra=1")
        self.assertEqual(self.conn.execute("SELECT COUNT(*) FROM ItemCompra").fetchone()[0], 0)

if __name__ == "__main__":
    unittest.main(verbosity=2)
