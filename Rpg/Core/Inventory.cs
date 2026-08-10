using RpgGame.Core.Items;

namespace RpgGame;

/// <summary>
/// Inventário do jogador.
/// </summary>
public class Inventory
{
    private readonly List<Item> _items = new();
    public IReadOnlyList<Item> Items => _items;

    public void Add(Item item) => _items.Add(item);
    public bool Remove(Item item) => _items.Remove(item);

    public Consumable? FindConsumable(string name) => _items.OfType<Consumable>().FirstOrDefault(i => i.Name == name);
    public Equipment? FindEquipment(string name) => _items.OfType<Equipment>().FirstOrDefault(i => i.Name == name);
}