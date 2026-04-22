using System.Globalization;
Console.WriteLine("Digite o codigo da primeira peça, quantidade e o valor: ");
string[] peca1 = Console.ReadLine().Split(' ');
string cod1 = peca1[0];
int quant1 = int.Parse(peca1[1]);
double valor1 = double.Parse(peca1[2], CultureInfo.InvariantCulture);
double total1 = quant1 * valor1;

Console.WriteLine("Digite o codigo da segunda peça, quantidade e o valor: ");
string[] peca2 = Console.ReadLine().Split(' ');
string cod2 = peca2[0];
int quant2 = int.Parse(peca2[1]);
double valor2 = double.Parse(peca2[2], CultureInfo.InvariantCulture);
double total2 = quant2 * valor2;

double total = total1 + total2;
Console.WriteLine("VALOR A PAGAR: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));