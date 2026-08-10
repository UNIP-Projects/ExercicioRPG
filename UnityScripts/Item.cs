using UnityEngine;

namespace UnityRpg.Core
{
    public enum ItemType { Consumable, Equipment }

    [CreateAssetMenu(menuName = "RPG/Item")]
    public class Item : ScriptableObject
    {
        public string ItemName;
        [TextArea] public string Description;
        public ItemType Type = ItemType.Consumable;
        // Consumable
        public int HpRestore;
        public int MpRestore;
        // Equipment modifiers
        public int AttackBonus;
        public int DefenseBonus;
    }
}