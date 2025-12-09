namespace ClassificadorPlayer;

public class Player()
{
    public int saldoRankeadas(int Wins, int Losses)
    {
        int Ratio = Wins - Losses;
        return Ratio;
    }

    public string? Classificacao(int Wins) => Wins switch
        {
        <= 10 => "Ferro",
        <= 20 => "Bronze",
        <= 50 => "Prata",
        <= 80 => "Ouro",
        <= 90 => "Diamante",
        <= 100 => "Lendário",
        _ => "Imortal"
    };
}
