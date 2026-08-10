using RpgGame.Core.Interfaces;

namespace RpgGame;

/// <summary>
/// Inimigo com IA simples.
/// </summary>
public class Enemy : IAttackable
{
    public string Name { get; set; }
    public Stats Stats { get; } = new();
    public List<Skill> Skills { get; } = new();

    public Enemy(string name, int hp, int mp, int atk, int def, int spd)
    {
        Name = name;
        Stats.MaxHP = Stats.HP = hp;
        Stats.MaxMP = Stats.MP = mp;
        Stats.Attack = atk;
        Stats.Defense = def;
        Stats.Speed = spd;
    }

    public void TakeDamage(int amount) => Stats.ApplyDamage(amount);

    /// <summary>
    /// Seleciona ação com IA simples: se HP < 30% e há habilidade de cura disponível, usa; caso contrário, se há habilidade disponível, 50% de chance de usar, senão ataca.
    /// </summary>
    public EnemyAction DecideAction(Random rng)
    {
        var healing = Skills.FirstOrDefault(s => s.IsHealing && s.IsAvailable && s.MpCost <= Stats.MP);
        if (Stats.HP < (int)(Stats.MaxHP * 0.3) && healing != null)
        {
            return new EnemyAction { Type = EnemyActionType.Skill, Skill = healing };
        }

        var availableSkills = Skills.Where(s => !s.IsHealing && s.IsAvailable && s.MpCost <= Stats.MP).ToList();
        if (availableSkills.Count > 0 && rng.NextDouble() < 0.5)
        {
            var chosen = availableSkills[rng.Next(availableSkills.Count)];
            return new EnemyAction { Type = EnemyActionType.Skill, Skill = chosen };
        }

        return new EnemyAction { Type = EnemyActionType.Attack };
    }
}

public enum EnemyActionType { Attack, Skill, Defend }

public class EnemyAction
{
    public EnemyActionType Type { get; set; }
    public Skill? Skill { get; set; }
}