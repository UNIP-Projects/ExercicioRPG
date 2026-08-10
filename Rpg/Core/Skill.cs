namespace RpgGame;

/// <summary>
/// Habilidade com custo de MP e cooldown.
/// </summary>
public class Skill
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int MpCost { get; set; }
    public int Power { get; set; } // bônus de poder que aumenta dano
    public int Cooldown { get; set; }
    public int CurrentCooldown { get; set; }
    public DamageType DamageType { get; set; }
    public bool IsHealing { get; set; }

    public bool IsAvailable => CurrentCooldown == 0;

    public void PutOnCooldown()
    {
        CurrentCooldown = Cooldown;
    }

    public void TickCooldown()
    {
        if (CurrentCooldown > 0)
            CurrentCooldown--;
    }
}