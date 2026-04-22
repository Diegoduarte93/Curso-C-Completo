using System.Globalization;

Console.WriteLine("Digite seu numero: ");
int numero = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o numero de horas trabalhadas: ");
double horas = double.Parse(Console.ReadLine());
Console.WriteLine("Digite o valor que recebe por hora: ");
double valor = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

double salario = horas * valor;

Console.WriteLine($"Numero do funcionario é {numero}");
Console.WriteLine("Valor total do salario é = R$ " + salario.ToString("f2", CultureInfo.InvariantCulture));