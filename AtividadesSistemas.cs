public static class AtividadesSistemas
{
    public static void Atividade19()
    {
     {
        Console.Write("Informe o saldo inicial: ");
        double saldo = double.Parse(Console.ReadLine()!);

        int opcao;

        do
        {
            Console.WriteLine("\n1 - Entrada");
            Console.WriteLine("2 - Saída");
            Console.WriteLine("3 - Encerrar");
            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine()!);

            if (opcao == 1)
            {
                Console.Write("Valor: ");
                double valor = double.Parse(Console.ReadLine()!);
                saldo += valor;
                Console.WriteLine("Entrada registrada. Saldo atual: R$ " + saldo);
            }
            else if (opcao == 2)
            {
                Console.Write("Valor: ");
                double valor = double.Parse(Console.ReadLine()!);

                if (valor <= saldo)
                {
                    saldo -= valor;
                    Console.WriteLine("Saída registrada. Saldo atual: R$ " + saldo);
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente. Saldo final: R$ " + saldo);
                }
            }

        } while (opcao != 3);
    }

    }

    public static void Atividade20()

     {
        Console.Write("Informe o estoque inicial: ");
        int estoque = int.Parse(Console.ReadLine()!);

        int opcao;

        do
        {
            Console.WriteLine("\n1 - Entrada");
            Console.WriteLine("2 - Saída");
            Console.WriteLine("3 - Consultar");
            Console.WriteLine("4 - Encerrar");
            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine()!);

            if (opcao == 1)
            {
                Console.Write("Quantidade: ");
                int qtd = int.Parse(Console.ReadLine()!);
                estoque += qtd;
                Console.WriteLine("Entrada registrada. Estoque atual: " + estoque);
            }
            else if (opcao == 2)
            {
                Console.Write("Quantidade: ");
                int qtd = int.Parse(Console.ReadLine()!);

                if (qtd <= estoque)
                {
                    estoque -= qtd;
                    Console.WriteLine("Saída registrada. Estoque atual: " + estoque);
                }
                else
                {
                    Console.WriteLine("Quantidade insuficiente em estoque. Estoque final: " + estoque);
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Estoque atual: " + estoque);
            }

        } while (opcao != 4);
    }
}