using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityRpg.Core
{
    // Inventário simples para UI (Grid)
    public class Inventory : MonoBehaviour
    {
        public List<Item> Items = new List<Item>();

        public void Add(Item item) => Items.Add(item);
        public bool Remove(Item item) => Items.Remove(item);

        public IEnumerable<Item> GetConsumables() => Items.Where(i => i.Type == ItemType.Consumable);
        public IEnumerable<Item> GetEquipment() => Items.Where(i => i.Type == ItemType.Equipment);
    }
}