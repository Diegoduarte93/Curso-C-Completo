Console.WriteLine("Digite 2 valores inteiros: ");
string[] valores = Console.ReadLine().Split(' ');
int valor1 = int.Parse(valores[0]);
int valor2 = int.Parse(valores[1]);

bool resultado1 = valor1 % 2 == 0;
bool resultado2 = valor2 % 2 == 0;

bool resultado3 = resultado1 && resultado2;

if (resultado3 == true)
{
    Console.WriteLine("Sao multiplos.");
}
else
{  
    Console.WriteLine("Nao sao multiplos.");
}