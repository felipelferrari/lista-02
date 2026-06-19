
using System;

public static class AtividadesRepeticao
{
    public static void Atividade11()
    {
        Console.WriteLine("Informe o número final da contagem: ");
        int numeroFinal = int.Parse(Console.ReadLine());
        for (int i = 1; i <= numeroFinal; i++)
        {
            Console.WriteLine(i);
        }
    }

    public static void Atividade12()
    {
        Console.Write("Informe o número inicial da contagem regressiva: ");
        int numero = int.Parse(Console.ReadLine());

        for (int i = numero; i >= 0; i--)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Fim da contagem.");
    }



    public static void Atividade13()
    {
        Console.Write("Informe o número da tabuada: ");
        int numero = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            int resultado = numero * i;
            Console.WriteLine(numero + " x " + i + " = " + resultado);
        }
    }
    public static void Atividade14()
    {
        Console.Write("Informe o primeiro valor: ");
double v1 = double.Parse(Console.ReadLine());

Console.Write("Informe o segundo valor: ");
double v2 = double.Parse(Console.ReadLine());

Console.Write("Informe o terceiro valor: ");
double v3 = double.Parse(Console.ReadLine());

Console.Write("Informe o quarto valor: ");
double v4 = double.Parse(Console.ReadLine());

Console.Write("Informe o quinto valor: ");
double v5 = double.Parse(Console.ReadLine());

double soma = v1 + v2 + v3 + v4 + v5;
double media = soma / 5;

Console.WriteLine("Soma dos valores: " + soma);
Console.WriteLine("Média dos valores: " + media);
    }
    public static void Atividade15() 
    {
    int positivos = 0;
int negativos = 0;
int zeros = 0;

for (int i = 1; i <= 10; i++)
{
    Console.Write("Informe um número: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero > 0)
    {
        positivos++;
    }
    else if (numero < 0)
    {
        negativos++;
    }
    else
    {
        zeros++;
    }
}

Console.WriteLine("Quantidade de positivos: " + positivos);
Console.WriteLine("Quantidade de negativos: " + negativos);
Console.WriteLine("Quantidade de zeros: " + zeros);
    }
    public static void Atividade16()
    {Console.Write("Informe a senha: ");
int senha = int.Parse(Console.ReadLine());

while (senha != 1234)
{
    Console.WriteLine("Senha incorreta. Tente novamente.");
    Console.Write("Informe a senha: ");
    senha = int.Parse(Console.ReadLine());
}

Console.WriteLine("Acesso permitido.");}
    public static void Atividade17()
    {
      
        int nota;

        Console.WriteLine("Informe uma nota de 0 a 10:");
        nota = Convert.ToInt32(Console.ReadLine());

        while (nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida. Informe novamente.");
            nota = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Nota registrada: " + nota);
    
    }

    public static void Atividade18()
     { 
        int quantidadeClientes;
        int tempoAtendimento;
        int tempoTotal = 0;
        int tempoMedio;

        Console.WriteLine("Informe a quantidade de clientes atendidos:");
        quantidadeClientes = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= quantidadeClientes; i++)
        {
            Console.WriteLine("Informe o tempo do atendimento:");
            tempoAtendimento = Convert.ToInt32(Console.ReadLine());

            tempoTotal = tempoTotal + tempoAtendimento;
        }

        tempoMedio = tempoTotal / quantidadeClientes;

        Console.WriteLine("Tempo total de atendimento: " + tempoTotal + " minutos");
        Console.WriteLine("Tempo médio por cliente: " + tempoMedio + " minutos");
    }
    }



