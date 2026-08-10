using RpgGame;
using Xunit;

namespace Rpg.Tests;

public class DamageCalculatorTests
{
    [Fact]
    public void Calculate_FixedRandom_ReturnsExpectedDamage()
    {
        var rng = new Random(42);
        // attackerAttack=10, defenderDefense=5, skillPower=0, critChance=0 -> sem crítico
        int dmg = DamageCalculator.Calculate(rng, 10, 5, 0, 0);
        // Com Random(42), a primeira variação esperada é +1: 10 + 1 - 5 = 6
        Assert.Equal(6, dmg);
    }
}