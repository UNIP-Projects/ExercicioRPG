namespace RpgGame.Systems;

/// <summary>
/// Mapa textual: Cidade, Floresta, Caverna. Possui encontros aleatórios e NPCs.
/// </summary>
public class World
{
    public enum Area { Cidade, Floresta, Caverna }
    public Area CurrentArea { get; private set; } = Area.Cidade;

    private readonly Random _rng;

    public World(Random? rng = null)
    {
        _rng = rng ?? new Random();
    }

    public void ShowArea()
    {
        Console.WriteLine($"\nVocê está na {CurrentArea}.");
        switch (CurrentArea)
        {
            case Area.Cidade:
                Console.WriteLine("Há um NPC: 'Ancião da Vila'. Você pode falar com ele.");
                break;
            case Area.Floresta:
                Console.WriteLine("Você ouve criaturas. Encontros são comuns aqui.");
                break;
            case Area.Caverna:
                Console.WriteLine("Escuro e perigoso. Inimigos mais fortes aparecem.");
                break;
        }
    }

    public void MoveTo(Area area)
    {
        CurrentArea = area;
        ShowArea();
    }

    public Enemy? RandomEncounter()
    {
        int roll = _rng.Next(100);
        int chance = CurrentArea switch
        {
            Area.Cidade => 10,
            Area.Floresta => 40,
            Area.Caverna => 60,
            _ => 30
        };
        if (roll < chance)
        {
            return CurrentArea switch
            {
                Area.Cidade => new Enemy("Ladrão", 60, 10, 9, 4, 6),
                Area.Floresta => new Enemy("Lobo", 80, 15, 11, 5, 7),
                Area.Caverna => new Enemy("Goblin Guerreiro", 100, 20, 12, 6, 6),
                _ => new Enemy("Slime", 50, 10, 8, 3, 4),
            };
        }
        return null;
    }
}