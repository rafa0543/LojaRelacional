# Roteiro de testes manuais — telas do aplicativo

Marque cada teste no Visual Studio, usando emulador ou Windows Machine.

| Tela | Teste | Resultado esperado | Validado? |
|---|---|---|---|
| Clientes | Salvar nome vazio | Exibir mensagem, sem gravar | [ ] |
| Clientes | RG com letras ou mais de 10 dígitos | Rejeitar | [ ] |
| Clientes | Telefone sem DDD | Rejeitar | [ ] |
| Clientes | Cadastrar RG repetido | Rejeitar por unicidade | [ ] |
| Clientes | Selecionar e editar nome | Atualizar registro | [ ] |
| Clientes | Excluir cliente sem compra | Excluir | [ ] |
| Clientes | Excluir cliente com compra | Bloquear exclusão | [ ] |
| Produtos | Salvar preço negativo ou zero | Rejeitar | [ ] |
| Produtos | Salvar estoque negativo | Rejeitar | [ ] |
| Produtos | Cadastrar, editar e excluir | Aplicar corretamente | [ ] |
| Compras | Criar sem cliente | Rejeitar | [ ] |
| Compras | Criar e alterar cliente/data | Atualizar | [ ] |
| Itens | Adicionar produto válido | Debitar estoque e somar total | [ ] |
| Itens | Adicionar duplicado na mesma compra | Rejeitar duplicidade | [ ] |
| Itens | Quantidade maior que estoque | Rejeitar, sem alteração parcial | [ ] |
| Itens | Alterar quantidade/produto | Estornar estoque antigo e atualizar novo | [ ] |
| Itens | Excluir item | Devolver estoque e recalcular total | [ ] |
| Compras | Excluir compra com itens | Devolver estoque, excluir itens e compra | [ ] |
| Geral | Fechar e abrir aplicativo | Dados persistem no SQLite | [ ] |

**Observação:** marque apenas após executar o teste. Estes campos não representam testes já aprovados.
