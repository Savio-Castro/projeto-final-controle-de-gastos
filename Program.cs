
using System.Data;

var carteira = new Carteira();
var categorias = new List<string> { "Alimentação", "Transporte", "Lazer", "Moradia", "Salário", "Outros" };
int opcao;

do
{
    Console.WriteLine("====== CONTROLE DE GASTOS ======");
    Console.WriteLine("1 - Novo lançamento | 2 - Listar | 3 - Saldo | 4 - Por categoria | 5 - Editar | 6 - Remover | 0 - Sair");
    Console.Write("Escolha uma opção válida:");

    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.WriteLine("Digite um número.");
        opcao = -1;
    }

    else if (opcao == 1)
    {
        Console.WriteLine("\nEscolheu 1 - Novo lançamento");

        // BLOCO 1 — CAMPO DESCRIÇÃO
        string descricao;
        do
        {
            Console.WriteLine("Digite uma descrição: ");
            descricao = (Console.ReadLine() ?? "").Trim();


            if (string.IsNullOrWhiteSpace(descricao))
            {
                Console.WriteLine("A descrição não pode ficar vazia. Tente novamente.");
            }
        } while (string.IsNullOrWhiteSpace(descricao));

        // BLOCO 2 — CAMPO VALOR
        double valor;
        bool valorValido;

        do
        {
            Console.WriteLine("Digite o valor (R$, maior que 0): ");
            valorValido = double.TryParse(Console.ReadLine(), out valor) && valor > 0;
        } while (!valorValido);

        // BLOCO 3 — CAMPO DATA
        DateTime data;

        Console.Write("Digite uma Data válida(dd/MM/yyyy): ");
        while (!DateTime.TryParse(Console.ReadLine(), out data))
        {
            Console.WriteLine("Data inválida! Digite de novo (ex: 15/12/2026)");
        }

        Console.WriteLine($"Data válida: {data.ToString("dd/MM/yyyy")}");

        // BLOCO 4 — CAMPO CATEGORIA
        int escolha = 0;
        bool valido = false;

        while (!valido)
        {
            for (int i = 0; i < categorias.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categorias[i]}");
            }

            Console.Write("Selecione uma categoria: ");
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out escolha) && escolha >= 1 && escolha <= categorias.Count)
            {
                valido = true;
            }
            else
            {
                Console.WriteLine("Categoria não existe. Tente novamente");
            }
        }

        string categoriaSelecionada = categorias[escolha - 1];
        Console.WriteLine($"Você escolheu: {categoriaSelecionada}");

        // BLOCO 5 — CAMPO TIPO
        // Permite escolher somente Receita ou Despesa.

        string tipo = "";

        while (tipo != "receita" && tipo != "despesa")
        {
            Console.WriteLine("Digite o tipo:");
            Console.WriteLine("1 - Receita");
            Console.WriteLine("2 - Despesa");
            Console.Write("Escolha: ");

            string entradaTipo = Console.ReadLine() ?? "";

            if (entradaTipo == "1")
            {
                tipo = "receita";
            }
            else if (entradaTipo == "2")
            {
                tipo = "despesa";
            }
            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }
        }

        // BLOCO 6 — CRIAR LANÇAMENTO
        var lancamento = new Lancamento
        {
            Descricao = descricao,
            Valor = valor,
            Data = data,
            Categoria = categoriaSelecionada,
            Tipo = tipo,
        };

        // BLOCO 7 — ADICIONAR À CARTEIRA
        carteira.Lancamentos.Add(lancamento);
        Console.WriteLine("Lançamento cadastrado!");
        Console.WriteLine();
    }
    else if (opcao == 2)
    {
        Console.WriteLine("\nEscolheu 2 - Listar");

        // BLOCO 8 — VERIFICAR LANÇAMENTOS
        if (carteira.Lancamentos.Count == 0)
        {
            Console.WriteLine("Nenhum Lançamento criado ainda.");
        }
        else
        {
            // BLOCO 9 — EXIBIR LANÇAMENTOS
            Console.WriteLine("=== Lançamento(s) Cadastrado(s) ===");

            foreach (Lancamento item in carteira.Lancamentos)
            {
                Console.WriteLine($"Descricao: {item.Descricao} | Valor: {item.Valor:F2} | Data: {item.Data:dd/MM/yyyy} | Categoria: {item.Categoria} | Tipo: {item.Tipo}");
            }
        }
        Console.WriteLine();
    }
    else if (opcao == 3)
    {
        // BLOCO 10 — EXIBIR SALDO
        // Chama o método Saldo da classe Carteira.
        // F2 exibe duas casas decimais.

        Console.WriteLine($"\nSaldo atual: R$ {carteira.Saldo():F2}");
        Console.WriteLine();
    }
    else if (opcao == 4)
    {
        // BLOCO 11 — RESUMO POR CATEGORIA
        Console.WriteLine("\nEscolheu 4 - Por categoria");

        bool encontrouDespesa = false;

        foreach (string itemCategoria in categorias)
        {
            double totalCategoria = 0;

            foreach (var lancamento in carteira.Lancamentos)
            {
                if (lancamento.Categoria == itemCategoria && lancamento.Tipo.ToLower() == "despesa")
                {
                    totalCategoria += lancamento.Valor;
                }
            }

            if (totalCategoria > 0)
            {
                Console.WriteLine($"{itemCategoria}: R$ {totalCategoria:F2}");
                encontrouDespesa = true;
            }
        }
         if (!encontrouDespesa) Console.WriteLine("Nenhuma despesa cadastrada.");
            Console.WriteLine();
    }


    // BLOCO 12 — EDITAR


    else if (opcao == 5)
    {
        Console.WriteLine("\nEscolheu 5 - Editar");


        if (carteira.Lancamentos.Count == 0)
        {
            Console.WriteLine("Nenhum lançamento para editar.");
        }
        else
        {

            for (int i = 0; i < carteira.Lancamentos.Count; i++)
            {
                var item = carteira.Lancamentos[i];
                Console.WriteLine($"{i + 1}. {item.Data:dd/MM/yyyy} | {item.Descricao} | {item.Categoria} | {item.Tipo} | R$ {item.Valor:F2}");
            }


            Console.Write("Número para editar: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= carteira.Lancamentos.Count)
            {

                var alvo = carteira.Lancamentos[num - 1];

                // EDITA A DESCRIÇÃO ATUAL (ENTER MANTÉM)
                Console.Write($"Nova descrição ({alvo.Descricao}): ");
                string novaDesc = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(novaDesc))
                    alvo.Descricao = novaDesc.Trim();

                // EDITA VALOR (ENTEM MANTÉM)
                Console.Write($"Novo valor ({alvo.Valor:F2}): ");
                string novoValorTexto = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(novoValorTexto))
                {
                    if (double.TryParse(novoValorTexto, out double novoValor) && novoValor > 0)
                        alvo.Valor = novoValor;
                    else
                        Console.WriteLine("Valor inválido; mantido o anterior.");
                }

                // EDITA DATA(ENTER MANTÉM)
                Console.Write($"Nova data ({alvo.Data:dd/MM/yyyy}): ");
                string novaDataTexto = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(novaDataTexto))
                {
                    if (DateTime.TryParseExact(novaDataTexto, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime novaData))
                        alvo.Data = novaData;
                    else
                        Console.WriteLine("Data inválida; mantida a anterior.");
                }

               // EDITA CATEGORIA (ENTER MANTÉM)
                Console.WriteLine($"Categoria atual: {alvo.Categoria}");
                for (int i = 0; i < categorias.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {categorias[i]}");
                }
                Console.Write("Nova categoria (Enter mantém): ");
                string novaCategoriaTexto = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(novaCategoriaTexto))
                {
                    if (int.TryParse(novaCategoriaTexto, out int catNum) && catNum >= 1 && catNum <= categorias.Count)
                        alvo.Categoria = categorias[catNum - 1];
                    else
                        Console.WriteLine("Categoria inválida; mantida a anterior.");
                }

                // EDITA TIPO (ENTER MANTÉM)
                Console.WriteLine($"Tipo atual: {alvo.Tipo} (1 - receita | 2 - despesa)");
                Console.Write("Novo tipo (Enter mantém): ");
                string novoTipoTexto = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(novoTipoTexto))
                {
                    if (novoTipoTexto == "1")
                        alvo.Tipo = "receita";
                    else if (novoTipoTexto == "2")
                        alvo.Tipo = "despesa";
                    else
                        Console.WriteLine("Tipo inválido; mantido o anterior.");
                }

                Console.WriteLine("Lançamento atualizado!");
            }
            else
            {
                Console.WriteLine("Número inválido.");
            }
        }
        Console.WriteLine();
    }


    // BLOCO 13 — REMOVER 

    else if (opcao == 6)
    {
        Console.WriteLine("\nEscolheu 6 - Remover");

        if (carteira.Lancamentos.Count == 0)
        {
            Console.WriteLine("Nenhum lançamento para remover.");
        }
        else
        {
            for (int i = 0; i < carteira.Lancamentos.Count; i++)
            {
                var item = carteira.Lancamentos[i];
                Console.WriteLine($"{i + 1}. {item.Data:dd/MM/yyyy} | {item.Descricao} | {item.Categoria} | {item.Tipo} | R$ {item.Valor:F2}");
            }

            Console.Write("Número para remover: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= carteira.Lancamentos.Count)
            {
                carteira.Lancamentos.RemoveAt(num - 1);
                Console.WriteLine("Lançamento removido!");
            }
            else
            {
                Console.WriteLine("Número inválido.");
            }
        }
        Console.WriteLine();
    }
    else
    {
        Console.WriteLine("Opção inválida. Escolha um número entre 0 e 6.");
        Console.WriteLine();
    }
} while (opcao != 0);
