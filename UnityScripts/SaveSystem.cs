using System.IO;
using UnityEngine;

namespace UnityRpg.Core
{
    [System.Serializable]
    public class GameState
    {
        public string PlayerName;
        public Stats Stats = new Stats();
        public string CurrentScene;
        // Inventory by item name
        public string[] InventoryItems;
        public Quest ActiveQuest;
    }

    public static class SaveSystem
    {
        const string FileName = "unity_save.json";

        public static void Save(GameState state)
        {
            var json = JsonUtility.ToJson(state, true);
            var path = Path.Combine(Application.persistentDataPath, FileName);
            File.WriteAllText(path, json);
            PlayerPrefs.SetString("last_save_path", path);
        }

        public static GameState Load()
        {
            var path = PlayerPrefs.GetString("last_save_path", Path.Combine(Application.persistentDataPath, FileName));
            if (!File.Exists(path)) return null;
            var json = File.ReadAllText(path);
            return JsonUtility.FromJson<GameState>(json);
        }
    }
}