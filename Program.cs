var carteira = new Carteira();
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
    else if(opcao == 1)
    {
        Console.WriteLine("Escolheu 1 - Novo lançamento");
    } 
    else if(opcao == 2)
    {
        Console.WriteLine("Escolheu 2 - Listar");
    }
    else if(opcao == 3)
    {
        Console.WriteLine("Escolheu 3 - Saldo");
    }
    else if(opcao == 4)
    {
         Console.WriteLine("Escolheu 4 - Por categoria");
    }
    else if(opcao == 5)
    {
        Console.WriteLine("Escolheu 5 - Editar");
    }
    else if(opcao == 6)
    {
        Console.WriteLine("Escolheu 6 - Remover");
    }
    else if(opcao != 0)
    {
        Console.WriteLine("Opção inválida.");
    }
} while (opcao != 0);
