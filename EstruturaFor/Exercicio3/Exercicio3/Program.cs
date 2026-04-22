using System.Globalization;
Console.Write("Digite a quantidade de testes: ");
int q= int.Parse(Console.ReadLine());

for (int i = 0; i < q; i++)
{
    Console.Write("Digite os valores: ");
    string[] input = Console.ReadLine().Split(' ');
    double teste1 = double.Parse(input[0], CultureInfo.InvariantCulture);
    double teste2 = double.Parse(input[1], CultureInfo.InvariantCulture);
    double teste3 = double.Parse(input[2], CultureInfo.InvariantCulture);

    double  media = (teste1 * 2.0 + teste2 * 3.0 + teste3 * 5.0) / 10.0;
    Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
}


