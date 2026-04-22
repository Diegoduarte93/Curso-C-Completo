using Exercicio3;
using System.Globalization;

Aluno aluno = new Aluno();

Console.Write("Nome do Aluno: ");
aluno.nome = Console.ReadLine();

Console.Write("Nota 1: ");
aluno.nota1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Nota 2: ");
aluno.nota2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.Write("Nota 3: ");
aluno.nota3 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.WriteLine("Nota Final: " + aluno.NotaFinal().ToString("F2", CultureInfo.InvariantCulture));

if (aluno.Aprovado())
{
    Console.WriteLine("APROVADO");
}
else
{
    Console.WriteLine("REPROVADO");
    Console.WriteLine("FALTARAM " + aluno.NotaRestante().ToString("F2", CultureInfo.InvariantCulture) + " PONTOS");
}