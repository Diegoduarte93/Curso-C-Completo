Console.Write("Digite um numero: ");
int n = int.Parse(Console.ReadLine());
int fat = 1;
for (int i = 1; i <= n; i++)
{
    fat = fat * i;

}   
Console.Write("Fatorial: " + fat);