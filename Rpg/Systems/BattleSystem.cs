using RpgGame.Core.Interfaces;
using RpgGame.Core.Items;

namespace RpgGame.Systems;

/// <summary>
/// Sistema de batalha em turnos: Atacar, Habilidade, Item, Defender, Fugir.
/// </summary>
public class BattleSystem
{
    private readonly Random _rng;

    public BattleSystem(Random? rng = null)
    {
        _rng = rng ?? new Random();
    }

    public bool StartBattle(Player player, Enemy enemy)
    {
        Console.WriteLine($"\nUm {enemy.Name} apareceu!");
        bool playerDefending = false;
        bool enemyDefending = false;

        while (player.Stats.IsAlive && enemy.Stats.IsAlive)
        {
            TickCooldowns(player, enemy);

            // Determina ordem por velocidade
            var turnOrder = new List<IAttackable> { player, enemy }.
                OrderByDescending(x => x.Stats.Speed).ToList();

            playerDefending = false;
            enemyDefending = false;

            foreach (var actor in turnOrder)
            {
                if (!actor.Stats.IsAlive) continue;

                if (actor == player)
                {
                    // Menu de batalha
                    Console.WriteLine($"\n[HP: {player.Stats.HP}/{player.Stats.MaxHP} | MP: {player.Stats.MP}/{player.Stats.MaxMP}] vs {enemy.Name} (HP {enemy.Stats.HP}/{enemy.Stats.MaxHP})");
                    Console.WriteLine("Escolha: 1) Atacar  2) Habilidade  3) Item  4) Defender  5) Fugir");
                    Console.Write("> ");
                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1": // Atacar
                            ExecuteAttack(player, enemy, enemyDefending);
                            break;
                        case "2": // Habilidade
                            UseSkillMenu(player, enemy, enemyDefending);
                            break;
                        case "3": // Item
                            UseItemMenu(player);
                            break;
                        case "4": // Defender
                            playerDefending = true;
                            Console.WriteLine("Você se defende, reduzindo dano no próximo ataque.");
                            break;
                        case "5": // Fugir
                            if (TryFlee(player, enemy))
                            {
                                Console.WriteLine("Você fugiu com sucesso!");
                                return false; // batalha não vencida
                            }
                            else
                            {
                                Console.WriteLine("Não conseguiu fugir!");
                            }
                            break;
                        default:
                            Console.WriteLine("Ação inválida.");
                            break;
                    }
                }
                else // Enemy turn
                {
                    var action = enemy.DecideAction(_rng);
                    if (action.Type == EnemyActionType.Attack)
                    {
                        ExecuteAttack(enemy, player, playerDefending);
                    }
                    else if (action.Type == EnemyActionType.Skill && action.Skill != null)
                    {
                        ExecuteSkill(enemy, player, action.Skill, playerDefending);
                    }
                    else
                    {
                        enemyDefending = true;
                        Console.WriteLine($"{enemy.Name} se defende.");
                    }
                }

                if (!player.Stats.IsAlive || !enemy.Stats.IsAlive) break;
            }
        }

        if (player.Stats.IsAlive)
        {
            int xpGain = 25 + enemy.Stats.Level * 5;
            Console.WriteLine($"\nVocê derrotou {enemy.Name}! Ganhou {xpGain} XP.");
            player.Stats.AddXP(xpGain);
            return true;
        }
        else
        {
            Console.WriteLine("\nVocê foi derrotado...");
            return false;
        }
    }

    private void TickCooldowns(Player player, Enemy enemy)
    {
        foreach (var s in player.Skills) s.TickCooldown();
        foreach (var s in enemy.Skills) s.TickCooldown();
    }

    private void ExecuteAttack(IAttackable attacker, IAttackable defender, bool defenderDefending)
    {
        int power = 0;
        double critChance = 0.1;
        int def = defender.Stats.Defense + (defenderDefending ? 2 : 0);
        int dmg = DamageCalculator.Calculate(_rng, attacker.Stats.Attack, def, power, critChance);
        defender.TakeDamage(dmg);
        Console.WriteLine($"{attacker.Name} ataca e causa {dmg} de dano em {defender.Name}.");
    }

    private void ExecuteSkill(IAttackable attacker, IAttackable defender, Skill skill, bool defenderDefending)
    {
        if (attacker.Stats.MP < skill.MpCost || !skill.IsAvailable)
        {
            Console.WriteLine($"{attacker.Name} falhou ao usar {skill.Name}.");
            return;
        }
        attacker.Stats.ConsumeMP(skill.MpCost);
        skill.PutOnCooldown();

        if (skill.IsHealing)
        {
            int heal = Math.Max(1, skill.Power + _rng.Next(0, 4));
            attacker.Stats.HealHP(heal);
            Console.WriteLine($"{attacker.Name} usa {skill.Name} e cura {heal} HP.");
            return;
        }

        int def = defender.Stats.Defense + (defenderDefending ? 2 : 0);
        int dmg = DamageCalculator.Calculate(_rng, attacker.Stats.Attack, def, skill.Power, 0.15);
        defender.TakeDamage(dmg);
        Console.WriteLine($"{attacker.Name} usa {skill.Name} e causa {dmg} de dano em {defender.Name}.");
    }

    private void UseSkillMenu(Player player, Enemy enemy, bool enemyDefending)
    {
        for (int i = 0; i < player.Skills.Count; i++)
        {
            var s = player.Skills[i];
            Console.WriteLine($"{i + 1}) {s.Name} (Custo {s.MpCost} MP, CD {s.CurrentCooldown}/{s.Cooldown})");
        }
        Console.Write("Escolha habilidade: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= player.Skills.Count)
        {
            var skill = player.Skills[idx - 1];
            ExecuteSkill(player, enemy, skill, enemyDefending);
        }
        else
        {
            Console.WriteLine("Seleção inválida.");
        }
    }

    private void UseItemMenu(Player player)
    {
        var consumables = player.Inventory.Items.OfType<Consumable>().ToList();
        if (consumables.Count == 0)
        {
            Console.WriteLine("Nenhum consumível disponível.");
            return;
        }
        for (int i = 0; i < consumables.Count; i++)
        {
            var c = consumables[i];
            string eff = c.HpRestore > 0 ? $"+{c.HpRestore} HP" : $"+{c.MpRestore} MP";
            Console.WriteLine($"{i + 1}) {c.Name} ({eff})");
        }
        Console.Write("Escolha item: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= consumables.Count)
        {
            var item = consumables[idx - 1];
            player.UseConsumable(item);
            Console.WriteLine($"Você usa {item.Name}.");
        }
        else
        {
            Console.WriteLine("Seleção inválida.");
        }
    }

    private bool TryFlee(Player player, Enemy enemy)
    {
        double chance = 0.3 + (player.Stats.Speed - enemy.Stats.Speed) * 0.05;
        chance = Math.Clamp(chance, 0.1, 0.8);
        return _rng.NextDouble() < chance;
    }
}