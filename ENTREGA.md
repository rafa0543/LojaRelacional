# Conferência dos requisitos da TDE

**Enunciado usado:** `TDE – Banco de Dados Relacional com MAUI (1).pdf`, página única.

| Exigência do enunciado | Local no código | Como conferir |
|---|---|---|
| Banco relacional com Cliente, Produto, Compra, ItemCompra | `Resources/Raw/esquema.sql`; `Models/` | Verificar as quatro tabelas, chaves primárias e estrangeiras |
| Menu principal com acesso a Clientes, Produtos e Compras | `Pages/PaginaInicial.cs` | Iniciar aplicativo e entrar nas três páginas |
| Validações de dados no back-end das páginas antes do acesso ao banco | `Services/Validacoes.cs`, `Services/Dinheiro.cs` e eventos de salvar nas páginas; regras relacionais em `Data/LojaDatabase.cs` | Tentar nome vazio, RG inválido, preço negativo e estoque insuficiente |
| CRUD completo da tabela Cliente | `Pages/PaginaClientes.cs`, `Data/LojaDatabase.cs` | Cadastrar, listar, selecionar e editar, excluir |
| CRUD completo da tabela Produto | `Pages/PaginaProdutos.cs`, `Data/LojaDatabase.cs` | Cadastrar, listar, selecionar e editar, excluir |
| CRUD completo da tabela Compra | `Pages/PaginaCompras.cs`, `Data/LojaDatabase.cs` | Cadastrar, listar, editar cliente/data e excluir |
| CRUD completo da tabela ItemCompra | `Pages/PaginaItensCompra.cs`, `Data/LojaDatabase.cs` | Adicionar, listar, editar produto/quantidade e excluir |

## Funcionalidades adicionais

- Estoque decrementado ao adicionar item e restituído na exclusão/edição.
- Total da compra recalculado no próprio repositório SQLite.
- Transações SQL para evitar operações parcialmente concluídas.
- Bloqueio de exclusões que quebrariam referências de clientes e produtos.
- Visualização de compras com nome do cliente e de itens com nome do produto.

## Estado da verificação

- [x] Estrutura relacional criada e validada no SQLite em memória.
- [x] Testes automatizados das chaves, restrições e operações SQL: 5 cenários aprovados.
- [x] Arquivos de configuração XML conferidos quanto à sintaxe.
- [ ] Compilação do projeto .NET MAUI em Windows/Android — **não executada neste ambiente por falta do SDK .NET/MAUI**.
- [ ] Testes de interface no Visual Studio — **devem ser feitos antes da apresentação/entrega**.

Não incluir capturas de tela falsas nem declarar que o aplicativo foi executado sem ter feito esse teste.
