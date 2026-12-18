# Controle de Gastos

Aplicação de console em C# para controle financeiro pessoal (receitas e despesas), criada em dupla durante a mentoria **Primeiros Commits**.

## Integrantes
- Anderson Lucas ([GitHub](https://github.com/andersonresgatar))
- Sávio Castro ([GitHub](https://github.com/Savio-Castro))

## Como funciona
Menu interativo no terminal com validação de entrada para gerenciar lançamentos em memória:
- **1 - Novo lançamento:** cadastra descrição, valor (maior que 0), data (`dd/MM/yyyy`), categoria e tipo (`Receita` ou `Despesa`).
- **2 - Listar:** exibe todos os lançamentos cadastrados.
- **3 - Saldo:** calcula e mostra o saldo atual (`receitas - despesas`).
- **4 - Por categoria:** agrupa e soma o total de despesas por categoria.
- **5 - Editar:** altera descrição e/ou valor de um lançamento existente (Enter mantém o valor atual).
- **6 - Remover:** exclui um lançamento da carteira.
- **0 - Sair:** encerra a aplicação.

## Estrutura do Projeto
- `Program.cs`: loop principal, menu e interação com o usuário.
- `Lancamento.cs`: modelo com `Descricao`, `Valor`, `Data`, `Categoria` e `Tipo`.
- `Carteira.cs`: coleção de lançamentos e cálculo de saldo.

## Como executar
No terminal, dentro da pasta do projeto, execute:

```bash
dotnet run
```