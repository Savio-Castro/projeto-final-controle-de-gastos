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
        Console.WriteLine("Escolheu 1 - Novo lançamento");

        //Campo Descrição
        Console.WriteLine("Digite uma descrição: ");
        string descricao = Console.ReadLine()!;

        //Campo Valor
        double valor;
        bool valorValido;

        do
        {
            Console.WriteLine("Digite o valor (R$, maior que 0): ");
            valorValido = double.TryParse(Console.ReadLine(), out valor) && valor > 0;
        } while (!valorValido);

        //Campo Data
        DateTime data;

        Console.Write("Digite uma Data válida(dd/MM/yyyy): ");
        while (!DateTime.TryParse(Console.ReadLine(), out data))
        {
            Console.WriteLine("Data inválida! Digite de novo (ex: 15/12/2026)");
        }

        Console.WriteLine($"Data válida: {data.ToString("dd/MM/yyyy")}");

       // Campo Categoria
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
        // Campo Tipo
        Console.WriteLine("Digite um tipo: ");
        string tipo = Console.ReadLine()!;

        var lancamento = new Lancamento
        {
            Descricao = descricao,
            Valor = valor,
            Data = data,
            Categoria = categoriaSelecionada,
            Tipo = tipo,
        };

        carteira.Lancamentos.Add(lancamento);
        Console.WriteLine("Lançamento cadastrado! ");
    }
    else if (opcao == 2)
    {
        Console.WriteLine("Escolheu 2 - Listar");

        if (carteira.Lancamentos.Count == 0)
        {
            Console.WriteLine("Nenhum Lançamento criado ainda.");
        }
        else
        {
            Console.WriteLine("=== Lançamento(s) Cadastrado(s) ===");

            foreach (Lancamento item in carteira.Lancamentos)
            {
                Console.WriteLine($"Descricao: {item.Descricao} | Valor: {item.Valor:F2} | Data: {item.Data:dd/MM/yyyy} | Categoria: {item.Categoria} | Tipo: {item.Tipo}");
            }
        }

    }
   
else if (opcao == 3)
{
    // MUDEI AQUI PARA PARA EXIBIR SALDO
    //AGORA ESTA CHAMANDO O MÉTODO SALDO DA CLASSE CARTEIRA
    // OBS: F2 PARA VALORES C/ DUAS CASAS DECIMAIS

    Console.WriteLine($"Saldo atual: R$ {carteira.Saldo():F2}");
}

    else if (opcao == 4)
    {
        Console.WriteLine("Escolheu 4 - Por categoria");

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
            }
        }
    }
    else if (opcao == 5)
    {
        Console.WriteLine("Escolheu 5 - Editar");
    }
    else if (opcao == 6)
    {
        Console.WriteLine("Escolheu 6 - Remover");
    }
    else if (opcao != 0)
    {
        Console.WriteLine("Opção inválida.");
    }
} while (opcao != 0);

