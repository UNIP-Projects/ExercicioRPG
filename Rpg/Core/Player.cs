using RpgGame.Core.Interfaces;
using RpgGame.Core.Items;

namespace RpgGame;

/// <summary>
/// Entidade do jogador com nome, classe, stats, habilidades e inventário.
/// </summary>
public class Player : IAttackable
{
    public string Name { get; set; }
    public PlayerClass Class { get; set; }
    public Stats Stats { get; } = new();
    public Inventory Inventory { get; } = new();
    public List<Skill> Skills { get; } = new();

    public Equipment? Weapon { get; private set; }
    public Equipment? Armor { get; private set; }

    public Player(string name, PlayerClass playerClass)
    {
        Name = name;
        Class = playerClass;
        InitializeClassDefaults();
    }

    private void InitializeClassDefaults()
    {
        switch (Class)
        {
            case PlayerClass.Guerreiro:
                Stats.MaxHP = Stats.HP = 120;
                Stats.MaxMP = Stats.MP = 20;
                Stats.Attack = 12;
                Stats.Defense = 8;
                Stats.Speed = 5;
                Skills.Add(new Skill { Name = "Golpe Poderoso", Description = "Ataque físico potente.", MpCost = 4, Power = 4, Cooldown = 2, DamageType = DamageType.Fisico });
                break;
            case PlayerClass.Mago:
                Stats.MaxHP = Stats.HP = 90;
                Stats.MaxMP = Stats.MP = 40;
                Stats.Attack = 10;
                Stats.Defense = 5;
                Stats.Speed = 6;
                Skills.Add(new Skill { Name = "Bola de Fogo", Description = "Dano mágico de fogo.", MpCost = 5, Power = 6, Cooldown = 2, DamageType = DamageType.Magico });
                Skills.Add(new Skill { Name = "Cura", Description = "Restaura HP.", MpCost = 4, Power = 15, Cooldown = 3, DamageType = DamageType.Magico, IsHealing = true });
                break;
            case PlayerClass.Arqueiro:
                Stats.MaxHP = Stats.HP = 100;
                Stats.MaxMP = Stats.MP = 30;
                Stats.Attack = 11;
                Stats.Defense = 6;
                Stats.Speed = 8;
                Skills.Add(new Skill { Name = "Flecha Tripla", Description = "Ataque múltiplo.", MpCost = 4, Power = 5, Cooldown = 3, DamageType = DamageType.Fisico });
                break;
        }

        // Itens iniciais
        Inventory.Add(new Consumable { Name = "Poção de HP", Description = "Recupera 25 HP.", HpRestore = 25 });
        Inventory.Add(new Consumable { Name = "Poção de MP", Description = "Recupera 15 MP.", MpRestore = 15 });
        Inventory.Add(new Equipment { Name = "Espada Simples", Description = "+2 ATK.", AttackBonus = 2, DefenseBonus = 0, Slot = EquipmentSlot.Weapon });
        Inventory.Add(new Equipment { Name = "Armadura de Couro", Description = "+1 DEF.", AttackBonus = 0, DefenseBonus = 1, Slot = EquipmentSlot.Armor });
    }

    public void Equip(Equipment equipment)
    {
        if (equipment.Slot == EquipmentSlot.Weapon)
        {
            if (Weapon != null)
            {
                Stats.Attack -= Weapon.AttackBonus;
            }
            Weapon = equipment;
            Stats.Attack += equipment.AttackBonus;
        }
        else
        {
            if (Armor != null)
            {
                Stats.Defense -= Armor.DefenseBonus;
            }
            Armor = equipment;
            Stats.Defense += equipment.DefenseBonus;
        }
    }

    public void UseConsumable(Consumable consumable)
    {
        if (consumable.HpRestore > 0) Stats.HealHP(consumable.HpRestore);
        if (consumable.MpRestore > 0) Stats.HealMP(consumable.MpRestore);
        Inventory.Remove(consumable);
    }

    public void TakeDamage(int amount) => Stats.ApplyDamage(amount);
}