using RpgGame;
using Xunit;

namespace Rpg.Tests;

public class LevelUpTests
{
    [Fact]
    public void AddXP_LevelsUp_IncreasesStats()
    {
        var stats = new Stats
        {
            Level = 1,
            XP = 0,
            XPToNext = 10,
            MaxHP = 100,
            HP = 100,
            MaxMP = 30,
            MP = 30,
            Attack = 10,
            Defense = 5,
            Speed = 5
        };

        stats.AddXP(12); // deve subir 1 nível (10) e sobrar 2 XP

        Assert.Equal(2, stats.Level);
        Assert.Equal(2, stats.XP);
        Assert.True(stats.MaxHP > 100);
        Assert.True(stats.MaxMP > 30);
        Assert.True(stats.Attack > 10);
        Assert.True(stats.Defense > 5);
        Assert.True(stats.Speed > 5);
        Assert.Equal(stats.MaxHP, stats.HP); // cheio ao subir nível
        Assert.Equal(stats.MaxMP, stats.MP);
    }
}