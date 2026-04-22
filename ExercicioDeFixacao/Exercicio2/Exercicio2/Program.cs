using Exercicio2;
using System.Globalization;
Funcionario func = new Funcionario();

Console.Write("Nome: ");
func.nome = Console.ReadLine();
Console.Write("Salário: ");
func.salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
Console.Write("Imposto: ");
func.imposto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.WriteLine();
Console.WriteLine("Funcionário: " + func);
Console.WriteLine();

Console.Write("Digite a porcentagem para aumentar o salário: ");
func.AumentarSalario(double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture));

Console.WriteLine();
Console.WriteLine("Dados atualizados: " + func);