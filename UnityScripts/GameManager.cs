using System.Linq;
using UnityEngine;

namespace UnityRpg.Core
{
    // Singleton simples para gerenciar Player e fluxo
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public string PlayerName = "Herói";
        public Stats PlayerStats = new Stats();
        public Inventory PlayerInventory;
        public QuestSystem QuestSystem;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void GrantReward(Quest q)
        {
            PlayerStats.AddXP(q.RewardXp);
            if (q.RewardItem != null) PlayerInventory.Add(q.RewardItem);
        }

        public void Save()
        {
            var state = new GameState
            {
                PlayerName = PlayerName,
                Stats = PlayerStats,
                CurrentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                InventoryItems = PlayerInventory.Items.Select(i => i.ItemName).ToArray(),
                ActiveQuest = QuestSystem.ActiveQuest
            };
            SaveSystem.Save(state);
        }

        public void Load()
        {
            var state = SaveSystem.Load();
            if (state == null) return;
            PlayerName = state.PlayerName;
            PlayerStats = state.Stats;
            // Nota: reconstrução de itens por nome depende do catálogo criado pelo usuário
        }
    }
}