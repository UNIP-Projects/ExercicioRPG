namespace RpgGame.Core.Items;

/// <summary>
/// Equipamentos: arma/armadura que alteram atributos.
/// </summary>
public class Equipment : Item
{
    public int AttackBonus { get; set; }
    public int DefenseBonus { get; set; }
    public EquipmentSlot Slot { get; set; }
}

public enum EquipmentSlot
{
    Weapon,
    Armor
}