using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TheParadise.UI;

namespace TheParadise.Gameplay
{
    [Serializable]
    public class ParadiseSaveData
    {
        public float playerX;
        public float playerY;
        public float playerZ;
        public int cash;
        public int respect;
        public int completedStoryMissions;
        public int graphicsPreset = 1;
        public List<InventoryEntry> inventory = new List<InventoryEntry>();
    }

    /// <summary>
    /// JSON Save & Load manager persisting Anurag's progress on Android internal storage.
    /// </summary>
    public class SaveLoadManager : MonoBehaviour
    {
        public static SaveLoadManager Instance { get; private set; }

        [SerializeField] private Transform playerTransform;
        private string SavePath => Path.Combine(Application.persistentDataPath, "the_paradise_save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SetPlayer(Transform player) => playerTransform = player;

        public void SaveGame(bool showHindiToast = true)
        {
            ParadiseSaveData data = new ParadiseSaveData();

            if (playerTransform != null)
            {
                Vector3 p = playerTransform.position;
                data.playerX = p.x;
                data.playerY = p.y;
                data.playerZ = p.z;
            }

            if (EconomyInventoryManager.Instance != null)
            {
                data.cash = EconomyInventoryManager.Instance.Cash;
                data.respect = EconomyInventoryManager.Instance.Respect;
                data.inventory = EconomyInventoryManager.Instance.ExportInventory();
            }

            if (MissionManager.Instance != null)
            {
                data.completedStoryMissions = MissionManager.Instance.CompletedStoryCount;
            }

            data.graphicsPreset = PlayerPrefs.GetInt("Paradise_GraphicsPreset", 1);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);

            if (showHindiToast && SubtitleUI.Instance != null)
            {
                SubtitleUI.Instance.ShowHindiLine("SYSTEM", "Game save ho gaya hai! Aapki progress surakshit hai.", 3.0f);
            }
            Debug.Log($"[THE PARADISE] Saved game to {SavePath}");
        }

        public bool LoadGame()
        {
            if (!File.Exists(SavePath)) return false;

            string json = File.ReadAllText(SavePath);
            ParadiseSaveData data = JsonUtility.FromJson<ParadiseSaveData>(json);
            if (data == null) return false;

            if (playerTransform != null)
            {
                CharacterController cc = playerTransform.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                playerTransform.position = new Vector3(data.playerX, data.playerY + 0.25f, data.playerZ);
                if (cc != null) cc.enabled = true;
            }

            if (EconomyInventoryManager.Instance != null)
            {
                EconomyInventoryManager.Instance.ImportState(data.cash, data.respect, data.inventory);
            }

            if (MissionManager.Instance != null)
            {
                MissionManager.Instance.SetCompletedStoryCount(data.completedStoryMissions);
            }

            if (SubtitleUI.Instance != null)
            {
                SubtitleUI.Instance.ShowHindiLine("SYSTEM", "Saved game load ho gaya! Aurelia Bay mein wapis swagat hai, Anurag.", 3.5f);
            }

            return true;
        }
    }
}
