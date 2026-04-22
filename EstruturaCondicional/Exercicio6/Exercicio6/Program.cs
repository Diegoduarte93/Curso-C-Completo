using System.Globalization;
Console.WriteLine("Digite um valor: ");
double valor = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

double result;
if (valor < 0 || valor > 100.00)
{
    Console.WriteLine("Fora de intervalo");
}
else if (valor <= 25.00){
    Console.WriteLine("Intervalo [0,25]");
}
else if (valor <=50.00){
    Console.WriteLine("Intervalo [25,50]");
}
else if (valor <=75.00){
    Console.WriteLine("Intervalo [50,75]");
}
else if (valor <= 100.00){
    Console.WriteLine("Intervalo [75,100]");
}

