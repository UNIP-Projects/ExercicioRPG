using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityRpg.Core
{
    // Sistema de batalha base (JRPG) com eventos para UI
    public class BattleSystem : MonoBehaviour
    {
        public Stats PlayerStats = new Stats();
        public Inventory PlayerInventory;
        public Enemy Enemy;
        public List<Skill> PlayerSkills = new List<Skill>();

        public event Action<string> OnLog; // mensagens para a UI
        public event Action OnStateChanged; // atualizar UI

        System.Random _rng = new System.Random();

        public void StartBattle(Enemy enemy)
        {
            Enemy = enemy;
            Log($"Encontrou {Enemy.Data.EnemyName}!");
            OnStateChanged?.Invoke();
        }

        public void Attack()
        {
            int variation = _rng.Next(-2, 3);
            int dmg = Math.Max(1, PlayerStats.Attack + variation - Enemy.Stats.Defense);
            Enemy.Stats.ApplyDamage(dmg);
            Log($"Você ataca e causa {dmg} de dano.");
            EnemyTurn();
            OnStateChanged?.Invoke();
        }

        public void UseSkill(int index)
        {
            if (index < 0 || index >= PlayerSkills.Count) return;
            var s = PlayerSkills[index];
            if (s.CurrentCooldown > 0 || PlayerStats.MP < s.MpCost)
            {
                Log("Habilidade indisponível.");
                return;
            }
            PlayerStats.ConsumeMP(s.MpCost);
            s.CurrentCooldown = s.Cooldown;
            if (s.IsHealing)
            {
                int heal = Math.Max(1, s.Power + _rng.Next(0, 4));
                PlayerStats.HealHP(heal);
                Log($"Você usa {s.name} e cura {heal} HP.");
            }
            else
            {
                int variation = _rng.Next(-2, 3);
                int dmg = Math.Max(1, PlayerStats.Attack + s.Power + variation - Enemy.Stats.Defense);
                Enemy.Stats.ApplyDamage(dmg);
                Log($"Você usa {s.name} e causa {dmg} de dano.");
            }
            EnemyTurn();
            OnStateChanged?.Invoke();
        }

        public void UseItem(Item item)
        {
            if (item.Type == ItemType.Consumable)
            {
                if (item.HpRestore > 0) PlayerStats.HealHP(item.HpRestore);
                if (item.MpRestore > 0) PlayerStats.HealMP(item.MpRestore);
                PlayerInventory.Remove(item);
                Log($"Usou {item.ItemName}.");
                EnemyTurn();
            }
            OnStateChanged?.Invoke();
        }

        public void Defend()
        {
            Log("Você se defende.");
            EnemyTurn(defenderDefenseBonus: 2);
            OnStateChanged?.Invoke();
        }

        public void Flee()
        {
            double chance = 0.3 + (PlayerStats.Speed - Enemy.Stats.Speed) * 0.05;
            chance = Math.Clamp(chance, 0.1, 0.8);
            if (_rng.NextDouble() < chance)
            {
                Log("Fuga bem-sucedida!");
            }
            else
            {
                Log("Não conseguiu fugir.");
                EnemyTurn();
            }
            OnStateChanged?.Invoke();
        }

        void EnemyTurn(int defenderDefenseBonus = 0)
        {
            if (Enemy == null) return;
            int variation = _rng.Next(-2, 3);
            int dmg = Math.Max(1, Enemy.Stats.Attack + variation - (PlayerStats.Defense + defenderDefenseBonus));
            PlayerStats.ApplyDamage(dmg);
            Log($"{Enemy.Data.EnemyName} ataca e causa {dmg} de dano.");
        }

        void Update()
        {
            foreach (var s in PlayerSkills)
                if (s.CurrentCooldown > 0) s.CurrentCooldown--;
        }

        void Log(string msg) => OnLog?.Invoke(msg);
    }
}