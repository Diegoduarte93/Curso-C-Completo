Console.Write("Digite as coordenadas do ponto (x, y): ");
string[] coordenadas = Console.ReadLine().Split(' ');
int x = int.Parse(coordenadas[0]);
int y = int.Parse(coordenadas[1]);

while (x != 0 || y != 0)
{
    if (x > 0 && y > 0)
    {
        Console.WriteLine("O ponto está no primeiro quadrante.");
    }
    else if (x < 0 && y > 0)
    {
        Console.WriteLine("O ponto está no segundo quadrante.");
    }
    else if (x < 0 && y < 0)
    {
        Console.WriteLine("O ponto está no terceiro quadrante.");
    }
    else if (x > 0 && y < 0)
    {
        Console.WriteLine("O ponto está no quarto quadrante.");
    }
    Console.Write("Digite as coordenadas do ponto (x, y): ");
    coordenadas = Console.ReadLine().Split(' ');
    x = int.Parse(coordenadas[0]);
    y = int.Parse(coordenadas[1]);
}