public static class AtividadesCondicionais
{
    public static void Atividade01()
    {
        Console.WriteLine("idade do visitante");
        int idade = int.Parse(Console.ReadLine());

        if (idade < 16)
        {
            Console.WriteLine("Entrada liberada somente com responsável");
        }
        else
        {
            Console.WriteLine("Entrada liberada");
        }
    }


    public static void Atividade02()
    {
        Console.WriteLine("informe anota final do estudante");
        if (double.TryParse(Console.ReadLine(), out double notaFinal))
        {
            if (notaFinal >= 7.0)
            {
                Console.WriteLine("Aprovado");
            }
            else if (notaFinal >= 5.0)
            {
                Console.WriteLine("Recuperação");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }
        }
        else
        {
            Console.WriteLine("Valor inválido. Por favor, insira um número.");
        }
    }

    public static void Atividade03()
    {
        Console.WriteLine("temperatura atual em graus celsius: ");
        float temperatura = float.Parse(Console.ReadLine());
        if (temperatura < 18)
        {
            Console.WriteLine("ambiente frio");
        }
        else if (temperatura >= 18 && temperatura <= 26)
        {
            Console.WriteLine("ambiente confortável.");
        }
        else
        {
            Console.WriteLine("ambiente quente");
        }
    }
    public static void Atividade04()
    {
        Console.Write("Informe o valor total da compra: ");
        double ValorFinal = double.Parse(Console.ReadLine());

        double desconto = 0;
        double valorFinal = 0;

        if (ValorFinal >= 200)
        {

            desconto = ValorFinal * 0.10;
        }
        else
        {

            desconto = 0;
        }

        valorFinal = ValorFinal - desconto;

        Console.WriteLine();

        Console.WriteLine("Valor original: R$ " + ValorFinal);
        Console.WriteLine("Desconto aplicado: R$ " + desconto);
        Console.WriteLine("Valor final: R$ " + valorFinal);
    }

    public static void Atividade05()
    {
        Console.WriteLine("Informe a quantidade de tarefas concluídas:");
        int tarefasConcluidas = int.Parse(Console.ReadLine());
        int Meta = 50;
        if (tarefasConcluidas >= Meta)
        {
            Console.WriteLine("Meta atingida.");
            Console.WriteLine($"Tarefas concluídas: {tarefasConcluidas}");
        }

        else
        {
            Console.WriteLine("Meta não atingida.");
            Console.WriteLine($"Faltaram {Meta - tarefasConcluidas} tarefas.");
        }
    }
    public static void Atividade06()
    {
        Console.WriteLine("Informe a idade:");
        int idade = int.Parse(Console.ReadLine());
        if (idade >= 0 && idade <= 11)
        {
            Console.WriteLine("Faixa etária: criança");
        }
        else if (idade >= 12 && idade <= 17)
        {
            Console.WriteLine("Faixa etária: adolescente");
        }
        else if (idade >= 18 && idade <= 59)
        {
            Console.WriteLine("Faixa etária: adulto");
        }
        else if (idade >= 60)
        {
            Console.WriteLine("Faixa etária: idoso");
        }
    }
    public static void Atividade07()
    {
        Console.WriteLine("Informe o primeiro número:");
        int numero1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Informe o segundo número:");
        int numero2 = int.Parse(Console.ReadLine());
        if (numero1 > numero2)
        {
            Console.WriteLine($"O primeiro número é maior.");
        }
        else if (numero2 > numero1)
        {
            Console.WriteLine($"O segundo número é maior.");
        }
        else
        {
            Console.WriteLine("Os números são iguais.");
        }
    }
    public static void Atividade08()
    {
        Console.WriteLine("Informe a primeira pontuação:");
        int primeiraPontuacao = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Informe a segunda pontuação:");
        int segundaPontuacao = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Informe a terceira pontuação:");
        int terceiraPontuacao = int.Parse(Console.ReadLine()!);

        int maiorPontuacao = primeiraPontuacao;

        if (primeiraPontuacao == segundaPontuacao && segundaPontuacao == terceiraPontuacao)
        {
            Console.WriteLine("As três pontuações são iguais.");
        }
        else

            if (segundaPontuacao > maiorPontuacao)
            {
                maiorPontuacao = segundaPontuacao;
            }

        if (terceiraPontuacao > maiorPontuacao)
        {
            maiorPontuacao = terceiraPontuacao;
        }
        Console.WriteLine($"A maior pontuação é: {maiorPontuacao}");
    }

    public static void Atividade09()
    {
        Console.Write("Informe um número inteiro: ");
        int num = int.Parse(Console.ReadLine());

        if (num % 2 == 0)
            Console.WriteLine("O número informado é par.");
        else
            Console.WriteLine("O número informado é ímpar.");
    }

    public static void Atividade10()
    {
        Console.Write("Informe a idade do passageiro: ");
        int idade = int.Parse(Console.ReadLine());

        Console.Write("Informe o valor normal da passagem: ");
        double valor = double.Parse(Console.ReadLine());

        double valorFinal;

        if (idade <= 5)
            valorFinal = 0;
        else if (idade >= 60)
            valorFinal = valor / 2;
        else
            valorFinal = valor;

        Console.WriteLine("Valor normal da passagem: R$ " + valor);
        Console.WriteLine("Valor a pagar: R$ " + valorFinal);
    }

}