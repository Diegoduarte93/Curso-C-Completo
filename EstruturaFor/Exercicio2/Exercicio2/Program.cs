Console.Write("Digite a quantidade de valores: ");
int total = int.Parse(Console.ReadLine());
    
int inCount = 0;
int outCount = 0;

for (int i = 0; i < total; i++)
{
    Console.Write("Digite o valor: ");
    int N = int.Parse(Console.ReadLine());
    if (N >= 10 && N <= 20)
    {
        inCount ++;
    }
    else
    {
        outCount ++;
    }
    
}

Console.WriteLine($"In: {inCount}");
Console.WriteLine($"Out: {outCount}");