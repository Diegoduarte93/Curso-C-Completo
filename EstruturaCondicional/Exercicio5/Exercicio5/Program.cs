using System.Globalization;
Console.WriteLine("Digite o cod e a quantidade do item: ");
string[] input = Console.ReadLine().Split(' ');
int cod = int.Parse(input[0]);
int quantidade = int.Parse(input[1]);

double total;
if (cod == 1)
{
    total = quantidade * 4.0;
}else if (cod == 2)
{
    total = quantidade * 4.5;
}
else if (cod == 3)
{
    total = quantidade * 5.0;
}
else if (cod == 4)
{
    total = quantidade * 2.0;
}
else if (cod == 5)
{
    total = quantidade * 1.5;
}
else
{
    Console.WriteLine("Código inválido.");
    return;
}
;

Console.WriteLine("O valor total é de R$" + total.ToString("F2", CultureInfo.InvariantCulture));

