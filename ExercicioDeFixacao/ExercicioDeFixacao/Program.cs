using System;
using System.Globalization;

Console.WriteLine
("Entre com o seu nome completo: ");
string nomeCompleto = Console.ReadLine();
Console.WriteLine("Quantos quartos tem na sua casa ?");
int quartos = int.Parse(Console.ReadLine());
Console.WriteLine("Entre com o preço do produto: ");
double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
Console.WriteLine("Entre com seu ultimo nome, idade e altura: ");
string[] vet = Console.ReadLine().Split(' ');
string nome = vet[0];
int idade = int.Parse(vet[1]);
double altura = double.Parse(vet[2], CultureInfo.InvariantCulture);

Console.WriteLine(nomeCompleto);
Console.WriteLine(quartos);
Console.WriteLine(preco.ToString("f2", CultureInfo.InvariantCulture));
Console.WriteLine(nome);
Console.WriteLine(idade);
Console.WriteLine(altura.ToString("f2", CultureInfo.InvariantCulture));

