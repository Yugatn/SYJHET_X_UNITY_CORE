using System.IO;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using UnityEngine;

namespace AmbivalentSolipsism.Core.Save
{
    public sealed class SaveService : ISaveService
    {
        private readonly IEventBus _bus;

        public SaveService(IEventBus bus) { _bus = bus; }

        private static string PathFor(string slot)
        {
            string safe = string.IsNullOrWhiteSpace(slot) ? "slot1" : slot.Trim();
            return Path.Combine(Application.persistentDataPath, "echo_save_" + safe + ".json");
        }

        public void Save(SaveData data, string slot)
        {
            if (data == null) return;
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(PathFor(slot), json);
            _bus?.Publish(new GameSavedEvent(slot));
        }

        public SaveData Load(string slot)
        {
            string path = PathFor(slot);
            if (!File.Exists(path)) return null;
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            if (data != null) _bus?.Publish(new GameLoadedEvent(slot));
            return data;
        }

        public bool HasSave(string slot) { return File.Exists(PathFor(slot)); }

        public void Delete(string slot)
        {
            string path = PathFor(slot);
            if (File.Exists(path)) File.Delete(path);
        }

        public static string Serialize(SaveData data) { return JsonUtility.ToJson(data); }
        public static SaveData Deserialize(string json) { return JsonUtility.FromJson<SaveData>(json); }
    }
}
