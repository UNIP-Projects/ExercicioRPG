using System.Text.Json.Serialization;

namespace RpgGame;

/// <summary>
/// Atributos do personagem: nível, XP, HP/MP, ataque/defesa/velocidade.
/// </summary>
public class Stats
{
    public int Level { get; set; } = 1;
    public int XP { get; set; } = 0;
    public int XPToNext { get; set; } = 50;

    public int MaxHP { get; set; } = 100;
    public int HP { get; set; } = 100;
    public int MaxMP { get; set; } = 30;
    public int MP { get; set; } = 30;

    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 5;
    public int Speed { get; set; } = 5;

    [JsonIgnore]
    public bool IsAlive => HP > 0;

    public void HealHP(int amount)
    {
        HP = Math.Min(MaxHP, HP + amount);
    }

    public void HealMP(int amount)
    {
        MP = Math.Min(MaxMP, MP + amount);
    }

    public void ConsumeMP(int amount)
    {
        MP = Math.Max(0, MP - amount);
    }

    public void ApplyDamage(int amount)
    {
        HP = Math.Max(0, HP - Math.Max(0, amount));
    }

    public void AddXP(int amount)
    {
        XP += amount;
        while (XP >= XPToNext)
        {
            XP -= XPToNext;
            LevelUp();
        }
    }

    public void LevelUp()
    {
        Level++;
        // Aumento básico de atributos
        MaxHP += 15;
        MaxMP += 5;
        Attack += 3;
        Defense += 2;
        Speed += 1;
        // Recupera totalmente ao subir de nível
        HP = MaxHP;
        MP = MaxMP;
        // Curva de XP crescente
        XPToNext = (int)(XPToNext * 1.3) + 25;
    }
}