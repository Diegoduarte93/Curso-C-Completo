using Exercicio2;
using System.Globalization;
Funcionario fun1 = new Funcionario();
Funcionario fun2 = new Funcionario();

Console.WriteLine("Dados do primeiro funcionario: ");
Console.Write("Nome: ");
fun1.nome = Console.ReadLine();
Console.Write("Salario: ");
fun1.salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.WriteLine("Dados do segundo funcionario: ");
Console.Write("Nome: ");
fun2.nome = Console.ReadLine();
Console.Write("Salario: ");
fun2.salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

double media = (fun1.Media() + fun2.Media()) / 2.0;

Console.WriteLine("Salario medio: " + media.ToString("F2", CultureInfo.InvariantCulture));