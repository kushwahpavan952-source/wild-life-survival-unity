using System;
using System.IO;
using UnityEngine;
using WildLife.Environment;
using WildLife.Player;

namespace WildLife.Core
{
    [Serializable]
    public class Phase1SaveData
    {
        public float posX;
        public float posY;
        public float posZ;
        public float health;
        public float hunger;
        public float thirst;
        public float stamina;
        public int day;
        public float timeOfDay;
        public string savedUtc;
    }

    /// <summary>
    /// Offline JSON save/load system writing to Application.persistentDataPath (works completely offline on Android).
    /// </summary>
    public class OfflineSaveSystem : MonoBehaviour
    {
        private Transform _player;
        private SurvivalStats _stats;
        private DayNightCycle _dayNight;

        private string SavePath => Path.Combine(Application.persistentDataPath, "wildlife_phase1_save.json");

        public void Initialize(Transform player, SurvivalStats stats, DayNightCycle dayNight)
        {
            _player = player;
            _stats = stats;
            _dayNight = dayNight;
        }

        public bool HasSaveFile() => File.Exists(SavePath);

        public string SaveGame()
        {
            if (_player == null || _stats == null || _dayNight == null) return "Save failed: uninitialized";

            var data = new Phase1SaveData
            {
                posX = _player.position.x,
                posY = _player.position.y,
                posZ = _player.position.z,
                health = _stats.Health,
                hunger = _stats.Hunger,
                thirst = _stats.Thirst,
                stamina = _stats.Stamina,
                day = _dayNight.CurrentDay,
                timeOfDay = _dayNight.TimeOfDay,
                savedUtc = DateTime.UtcNow.ToString("O")
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            return $"Saved Day {data.day} offline.";
        }

        public string LoadGame()
        {
            if (!HasSaveFile()) return "No offline save found.";

            string json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<Phase1SaveData>(json);
            if (data == null) return "Save file corrupted.";

            var cc = _player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            _player.position = new Vector3(data.posX, data.posY + 0.2f, data.posZ);
            if (cc != null) cc.enabled = true;

            _stats.SetStats(data.health, data.hunger, data.thirst, data.stamina);
            _dayNight.SetTime(data.day, data.timeOfDay);
            return $"Loaded Day {data.day} save.";
        }
    }
}
