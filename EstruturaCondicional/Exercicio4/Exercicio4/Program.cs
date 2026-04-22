Console.WriteLine("Digite a hora inicial e hora final: ");
string[] horas = Console.ReadLine().Split(' ');
int horaInicial = int.Parse(horas[0]);
int horaFinal = int.Parse(horas[1]);

int duracao;
if (horaInicial < horaFinal)
{
    duracao = horaFinal - horaInicial;
}
else
{
    duracao = 24 - horaInicial + horaFinal;
}

Console.WriteLine($"O jogo durou {duracao} horas.");