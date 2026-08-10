using System;
using UnityEngine;

namespace UnityRpg.Core
{
    [Serializable]
    public class Quest
    {
        public string Title;
        [TextArea] public string Description;
        public int TargetKills = 2;
        public int CurrentKills = 0;
        public bool TalkedToNpc = false;
        public bool Completed = false;
        public int RewardXp = 40;
        public Item RewardItem;

        public void RegisterKill()
        {
            if (Completed) return;
            CurrentKills++;
            CheckComplete();
        }

        public void TalkToNpcAction()
        {
            TalkedToNpc = true;
            CheckComplete();
        }

        void CheckComplete()
        {
            if (TalkedToNpc && CurrentKills >= TargetKills) Completed = true;
        }
    }

    public class QuestSystem : MonoBehaviour
    {
        public Quest ActiveQuest;
        public event Action<Quest> OnQuestUpdated;

        public void EnsureIntroQuest()
        {
            if (ActiveQuest == null)
            {
                ActiveQuest = new Quest
                {
                    Title = "Defenda a Cidade",
                    Description = "Fale com o Ancião e derrote 2 inimigos.",
                    TargetKills = 2,
                    RewardXp = 40,
                };
            }
            OnQuestUpdated?.Invoke(ActiveQuest);
        }
    }
}