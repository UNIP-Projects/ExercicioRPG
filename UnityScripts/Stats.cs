using UnityEngine;

namespace UnityRpg.Core
{
    // Stats para Unity (similar ao terminal), serializável e amigável à UI.
    [System.Serializable]
    public class Stats
    {
        public int Level = 1;
        public int XP = 0;
        public int XPToNext = 50;
        public int MaxHP = 100;
        public int HP = 100;
        public int MaxMP = 30;
        public int MP = 30;
        public int Attack = 10;
        public int Defense = 5;
        public int Speed = 5;

        public bool IsAlive => HP > 0;

        public void HealHP(int amount) => HP = Mathf.Min(MaxHP, HP + amount);
        public void HealMP(int amount) => MP = Mathf.Min(MaxMP, MP + amount);
        public void ConsumeMP(int amount) => MP = Mathf.Max(0, MP - amount);
        public void ApplyDamage(int amount) => HP = Mathf.Max(0, HP - Mathf.Max(0, amount));
        public void AddXP(int amount)
        {
            XP += amount;
            while (XP >= XPToNext)
            {
                XP -= XPToNext;
                Level++;
                MaxHP += 15; MaxMP += 5; Attack += 3; Defense += 2; Speed += 1;
                HP = MaxHP; MP = MaxMP;
                XPToNext = Mathf.RoundToInt(XPToNext * 1.3f) + 25;
            }
        }
    }
}