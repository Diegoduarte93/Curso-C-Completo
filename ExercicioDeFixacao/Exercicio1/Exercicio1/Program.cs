using Exercicio1;
using System.Globalization;

Retangulo r = new Retangulo();

Console.WriteLine("Entre a largura e altura do retângulo: ");
r.Largura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
r.altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.WriteLine($"Área: {r.Area().ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Perímetro: {r.Perimetro().ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Diagonal: {r.Diagonal().ToString("F2", CultureInfo.InvariantCulture)}");
