# Loja Relacional — TDE .NET MAUI + SQLite

Projeto acadêmico baseado no enunciado **“TDE – Banco de Dados Relacional .NET MAUI”**.

## O que foi implementado

- **Menu principal**: acesso às páginas Clientes, Produtos, Compras e Itens de Compras.
- **CRUD completo para as quatro tabelas**: cadastrar (Create), listar/consultar (Read), editar (Update) e excluir (Delete).
- **Banco SQLite relacional**, persistido no armazenamento local privado do aplicativo.
- **Relacionamentos**: cada compra pertence a um cliente; cada item pertence a uma compra e aponta para um produto.
- **Validação antes do banco**: nome e tipo com até 50 caracteres, RG de 1 a 10 dígitos, telefone com DDD, preço positivo com 2 casas decimais, estoque não negativo, quantidade positiva, cliente e produto selecionados, data válida.
- **Regras de negócio**: o total da compra é recalculado pelo somatório dos itens; as alterações de itens descontam/devolvem estoque; excluir compra devolve estoque e remove seus itens; não é permitido excluir cliente com compras ou produto presente em itens; evita produto repetido na mesma compra.
- **Transações atômicas** no SQLite para manter compra, itens e estoque consistentes.

## Requisitos para abrir

- **Visual Studio 2026** no Windows, com a carga de trabalho **.NET Multi-platform App UI development** e **SDK do .NET 10**.
- Para executar no Windows, usar o destino **Windows Machine**; no Android, usar um emulador Android ou dispositivo físico com depuração USB.
- Conexão à internet apenas para restaurar o pacote NuGet na primeira compilação.

## Como executar

1. Extraia o arquivo ZIP.
2. Abra `LojaRelacional.sln` no Visual Studio.
3. Aguarde a restauração dos pacotes NuGet.
4. No seletor de plataforma, escolha **Windows Machine** ou o **emulador Android**.
5. Execute com **F5**.
6. Não é preciso criar o banco manualmente: o app executa `Resources/Raw/esquema.sql` na primeira inicialização.

Se o Visual Studio ainda não tiver o ambiente MAUI, abra **Visual Studio Installer > Modificar > .NET Multi-platform App UI development**. Pelo terminal também é possível conferir os workloads com `dotnet workload list`.

### Linha de comando (Windows com workloads instalados)

```powershell
dotnet restore .\LojaRelacional.csproj
dotnet build .\LojaRelacional.csproj -f net10.0-windows10.0.19041.0
```

## Passo a passo para demonstrar ao professor

1. Abra **Clientes**, registre um cliente com nome, RG e telefone.
2. Abra **Produtos**, cadastre dois produtos (por exemplo, *Caderno*, R$ 15,50, estoque 10, e *Caneta*, R$ 3,00, estoque 20).
3. Abra **Compras**, selecione o cliente e toque em **Salvar**. Uma compra com total inicial R$ 0,00 será criada.
4. Selecione a compra na lista e toque em **Gerenciar itens da compra**.
5. Adicione **2 Cadernos** e **3 Canetas**. Total esperado: **R$ 40,00**. Estoques: Caderno **8**, Caneta **17**.
6. Selecione o item de Caderno e altere de 2 para 1. Total esperado: **R$ 24,50**. Estoque do Caderno: **9**.
7. Exclua o item de Caneta. Total esperado: **R$ 15,50** e estoque da Caneta volta a **20**.
8. Tente registrar uma quantidade maior que o estoque; o aplicativo deve bloquear a operação sem descontar unidades.
9. Exclua a compra; o item restante deve ser removido e o estoque do Caderno deve voltar a **10**.
10. Demonstre a edição e a exclusão de clientes/produtos sem vínculos, e a proteção contra exclusão quando existirem vínculos.

## Modelo físico do banco de dados

Definições em [`Resources/Raw/esquema.sql`](Resources/Raw/esquema.sql).

```mermaid
erDiagram
    Cliente ||--o{ Compra : realiza
    Compra ||--o{ ItemCompra : contem
    Produto ||--o{ ItemCompra : aparece_em
    Cliente {
      int CodigoCliente PK
      string Nome
      long RG
      string Telefone
    }
    Produto {
      int CodigoProduto PK
      string NomeProduto
      string Tipo
      long Preco
      int QtdEstoque
    }
    Compra {
      int CodigoCompra PK
      date DataCompra
      long ValorTotal
      int CodigoCliente FK
    }
    ItemCompra {
      int CodigoItem PK
      int CodigoProduto FK
      int CodigoCompra FK
      int Quantidade
      long ValorParcial
    }
```

**Observações de implementação:** SQLite não possui tipo `MONEY` nativo. As colunas `Preco`, `ValorTotal` e `ValorParcial` mantêm os nomes do enunciado, porém armazenam **inteiros em centavos** para evitar erro de arredondamento monetário (por exemplo, o valor R$ 15,50 é gravado como `1550`). A data é registrada como texto em formato ISO `yyyy-MM-dd`, que é uma convenção compatível com SQLite. O campo `RG` é `INTEGER` de até 10 dígitos, conforme o modelo fornecido; zeros à esquerda não são preservados. O telefone mantém apenas os dígitos e exige DDD. O diagrama original usa `INT`/`NVARCHAR`/`MONEY`, enquanto SQLite trabalha com afinidades de tipo (INTEGER/TEXT).

Não há API ou servidor: os dados ficam no próprio aparelho/computador. Ao desinstalar o aplicativo, esses dados podem ser removidos junto com seu armazenamento.

## Organização do projeto

```text
LojaRelacional/
  LojaRelacional.sln            Solução para Visual Studio
  LojaRelacional.csproj         Projeto .NET MAUI
  MauiProgram.cs, App.cs        Inicialização e navegação
  Models/                      4 entidades e modelos de exibição
  Data/LojaDatabase.cs         Conexão, consultas, CRUD e transações
  Services/                    Validação e conversão monetária
  Pages/                       Menu e 4 telas de CRUD
  Components/Ui.cs             Estilo e componentes reutilizáveis
  Resources/Raw/esquema.sql    DDL do banco relacional
  Platforms/                   Pontos de entrada Android/Windows
  Testes/                      Teste de integridade SQL e roteiro manual
```

## Entrega via GitHub

Na pasta do projeto, execute:

```powershell
git init
git add .
git commit -m "TDE: aplicativo relacional MAUI com CRUD e SQLite"
git branch -M main
git remote add origin https://github.com/SEU-USUARIO/SEU-REPOSITORIO.git
git push -u origin main
```

Antes, crie o repositório vazio em sua conta GitHub e substitua `SEU-USUARIO/SEU-REPOSITORIO` pelo caminho real. **O código não foi enviado a uma conta GitHub automaticamente.**

## Verificação

O arquivo `Testes/testar_schema.py` verifica o esquema, as chaves estrangeiras e operações de banco diretamente no SQLite padrão do Python (`python Testes/testar_schema.py`). Como este material foi produzido em ambiente sem SDK .NET/MAUI, **não foi possível compilar ou executar as interfaces .NET MAUI aqui**. Antes de entregar, faça a compilação e o roteiro de demonstração no Visual Studio.

## Referências técnicas

- Microsoft Learn, [bancos de dados locais no .NET MAUI](https://learn.microsoft.com/pt-br/dotnet/maui/data-cloud/database-sqlite?view=net-maui-10.0).
- Pacote [sqlite-net-pcl](https://www.nuget.org/packages/sqlite-net-pcl) versão 1.11.285.
