Console.Write("Digite sua senha: ");
int senha = int.Parse(Console.ReadLine());

while (senha != null) { 
    if (senha == 2002) {
        Console.WriteLine("Acesso permitido.");
        break;
    } else {
        Console.WriteLine("Senha inválida. Tente novamente.");
        Console.Write("Digite sua senha: ");
        senha = int.Parse(Console.ReadLine());
    }
}
