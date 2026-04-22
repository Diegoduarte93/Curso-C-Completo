using System.Globalization;
Console.Write("Digite a quantidade de contas que deseja: ");
int quantidadeContas = int.Parse(Console.ReadLine());

for (int i = 0; i < quantidadeContas; i++)
{
    Console.Write("Digite os valores da conta: ");
    string[] conta = Console.ReadLine().Split(' ');
    double n1 = double.Parse(conta[0], CultureInfo.InvariantCulture);
    double n2 = double.Parse(conta[1], CultureInfo.InvariantCulture);

    if (n2 == 0)
    {
        Console.WriteLine("Divisão impossível");
    }
    else
    {
        double resultado = (double)n1 / n2;
        Console.WriteLine(resultado.ToString("F1", CultureInfo.InvariantCulture));
    }
}