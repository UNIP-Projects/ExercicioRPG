namespace RpgGame.Core.Items;

/// <summary>
/// Base para itens.
/// </summary>
public abstract class Item
{
    public string Name { get; set; }
    public string Description { get; set; }
}

public class Consumable : Item
{
    public int HpRestore { get; set; }
    public int MpRestore { get; set; }
}