using UnityEngine;

namespace UnityRpg.Core
{
    public enum EquipmentSlot { Weapon, Armor }

    [CreateAssetMenu(menuName = "RPG/Equipment")]
    public class Equipment : ScriptableObject
    {
        public string EquipmentName;
        public EquipmentSlot Slot = EquipmentSlot.Weapon;
        public int AttackBonus;
        public int DefenseBonus;
    }
}