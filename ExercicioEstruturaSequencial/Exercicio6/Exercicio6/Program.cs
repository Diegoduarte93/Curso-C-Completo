using System.Globalization;
Console.WriteLine("Digite tres valores com ponto flutuante de dupla precisão: ");
string [] valores = Console.ReadLine().Split(' ');
double a = double.Parse(valores[0], CultureInfo.InvariantCulture);
double b = double.Parse(valores[1], CultureInfo.InvariantCulture);
double c = double.Parse(valores[2], CultureInfo.InvariantCulture);

double triangulo = (a * c) / 2.0;
double circulo = 3.14159 * Math.Pow(c, 2);
double trapezio = ((a + b) * c) / 2.0;
double quadrado = b * b;
double retangulo = a * b;

Console.WriteLine($"Triangulo: {triangulo.ToString("F3", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Circulo: {circulo.ToString("F3", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Trapezio: {trapezio.ToString("F3", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Quadrado: {quadrado.ToString("F3", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Retangulo: {retangulo.ToString("F3", CultureInfo.InvariantCulture)}");