Console.WriteLine("Digite um número: ");
int numero = int.Parse(Console.ReadLine());
bool resultado = numero % 2 == 0;

if (resultado)
{
    Console.WriteLine("O número é par.");
}
else { 
    Console.WriteLine("O número é ímpar.");
}