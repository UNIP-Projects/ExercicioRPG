namespace RpgGame;

/// <summary>
/// Utilitário de cálculo de dano com suporte a crítico e variação aleatória.
/// </summary>
public static class DamageCalculator
{
    public static int Calculate(Random rng, int attackerAttack, int defenderDefense, int skillPower = 0, double critChance = 0.1)
    {
        int variation = rng.Next(-2, 3); // -2 a +2
        int baseDamage = attackerAttack + variation + skillPower - defenderDefense;
        baseDamage = Math.Max(1, baseDamage);

        bool critical = rng.NextDouble() < critChance;
        if (critical)
        {
            baseDamage = (int)Math.Round(baseDamage * 1.5);
        }

        return baseDamage;
    }
}