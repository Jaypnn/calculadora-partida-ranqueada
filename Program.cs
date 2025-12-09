using ClassificadorPlayer;

Console.WriteLine("--- Calculador de Rankeadas ---");

while(true) 
{
    Console.Write("Quantas vitórias? ");
    string? inputW = Console.ReadLine();

    Console.Write("Quantas derrotas? ");
    string? inputL = Console.ReadLine();

    if (int.TryParse(inputW, out int wins) && int.TryParse(inputL, out int losses)) 
    {
        Player player = new Player();
        Console.WriteLine($"O herói tem de saldo de {player.saldoRankeadas(wins, losses)} e está no nível de {player.Classificacao(wins)}.");
        break;
    }

    Console.WriteLine("Por favor, insira valores numéricos válidos para vitórias e derrotas.");
}