using System.Globalization;
Console.WriteLine("Digite o valor do raio: ");
double raio = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

double area = 3.14159 * raio * raio;

Console.WriteLine($"O total da area é " + area.ToString("f4", CultureInfo.InvariantCulture));
