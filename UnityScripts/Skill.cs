using UnityEngine;

namespace UnityRpg.Core
{
    public enum DamageType { Fisico, Magico }

    [CreateAssetMenu(menuName = "RPG/Skill")]
    public class Skill : ScriptableObject
    {
        public string SkillName;
        [TextArea] public string Description;
        public int MpCost = 3;
        public int Power = 4;
        public int Cooldown = 2;
        [HideInInspector] public int CurrentCooldown = 0;
        public DamageType DamageType = DamageType.Fisico;
        public bool IsHealing = false;
    }
}