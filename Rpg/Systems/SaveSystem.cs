using System.Text.Json;

namespace RpgGame.Systems;

/// <summary>
/// Sistema de salvar/carregar jogo em JSON.
/// </summary>
public static class SaveSystem
{
    public const string SaveFileName = "save.json";

    public static void Save(GameState state)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(state, options);
        File.WriteAllText(SaveFileName, json);
        Console.WriteLine($"Jogo salvo em {SaveFileName}.");
    }

    public static GameState? Load()
    {
        if (!File.Exists(SaveFileName))
        {
            Console.WriteLine("Nenhum save encontrado.");
            return null;
        }
        var json = File.ReadAllText(SaveFileName);
        var state = JsonSerializer.Deserialize<GameState>(json);
        Console.WriteLine("Save carregado.");
        return state;
    }
}

/// <summary>
/// Estado serializável do jogo (simplificado).
/// </summary>
public class GameState
{
    public string PlayerName { get; set; }
    public PlayerClass PlayerClass { get; set; }
    public Stats Stats { get; set; }
    public List<string> InventoryItems { get; set; } = new();
    public string CurrentArea { get; set; }
    public Quest? Quest { get; set; }
}