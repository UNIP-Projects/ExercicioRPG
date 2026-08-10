using System.Collections.Generic;
using UnityEngine;

namespace UnityRpg.Core
{
    [CreateAssetMenu(menuName = "RPG/Enemy")]
    public class EnemyData : ScriptableObject
    {
        public string EnemyName;
        public Stats BaseStats = new Stats();
        public List<Skill> Skills = new List<Skill>();
    }

    // Componente runtime para usar EnemyData
    public class Enemy : MonoBehaviour
    {
        public EnemyData Data;
        public Stats Stats = new Stats();

        void Awake()
        {
            if (Data != null)
            {
                Stats.Level = 1;
                Stats.MaxHP = Data.BaseStats.MaxHP;
                Stats.HP = Data.BaseStats.HP;
                Stats.MaxMP = Data.BaseStats.MaxMP;
                Stats.MP = Data.BaseStats.MP;
                Stats.Attack = Data.BaseStats.Attack;
                Stats.Defense = Data.BaseStats.Defense;
                Stats.Speed = Data.BaseStats.Speed;
            }
        }
    }
}