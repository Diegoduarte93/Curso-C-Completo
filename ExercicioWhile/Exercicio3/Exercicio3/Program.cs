Console.Write("Digite o tipo de combustivel (Gasolina, Etanol ou Diesel): ");
int tipoCombustivel = int.Parse(Console.ReadLine());

int alcool = 0;
int gasolina = 0;
int diesel = 0;

while (tipoCombustivel != 4)
{
    if (tipoCombustivel == 1)
    {
        alcool++;
    }
    else if (tipoCombustivel == 2)
    {
        gasolina++;
    }
    else if (tipoCombustivel == 3)
    {
        diesel++;
    }
    Console.Write("Digite o tipo de combustivel (Gasolina, Etanol ou Diesel): ");
    tipoCombustivel = int.Parse(Console.ReadLine());
}

Console.WriteLine("Muito Obrigado.");
Console.WriteLine("Alcool: " + alcool);
Console.WriteLine("Gasolina: " + gasolina);
Console.WriteLine("Diesel: " + diesel);