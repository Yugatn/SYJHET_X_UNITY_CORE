using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Каталог игры", fileName = "GameDataCatalog")]
    public sealed class GameDataCatalogSO : ScriptableObject
    {
        public EconomySettingsSO EconomySettings;
        public ReformSettingsSO ReformSettings;
        public DistortionSettingsSO DistortionSettings;
        public FactionSettingsSO FactionSettings;
        public FinaleSettingsSO FinaleSettings;
        public StealthSettingsSO StealthSettings;
        public List<ResourceDataSO> Resources = new List<ResourceDataSO>();
        public List<BuildingDataSO> Buildings = new List<BuildingDataSO>();
        public List<DroneDataSO> Drones = new List<DroneDataSO>();
        public List<WaveDataSO> Waves = new List<WaveDataSO>();
        public List<DecreeDataSO> Decrees = new List<DecreeDataSO>();
        public List<SpeechDataSO> Speeches = new List<SpeechDataSO>();
        public List<RecipeDataSO> Recipes = new List<RecipeDataSO>();
        public List<MinisterDataSO> Ministers = new List<MinisterDataSO>();
        public List<FactionDataSO> Factions = new List<FactionDataSO>();
        public List<StealthMissionDataSO> StealthMissions = new List<StealthMissionDataSO>();
        public List<ReformDataSO> Reforms = new List<ReformDataSO>();
        public List<CodexEntryDataSO> Codex = new List<CodexEntryDataSO>();

        public BuildingDataSO FindBuilding(string id) { return Buildings.Find(b => b != null && b.Id == id); }
        public DecreeDataSO FindDecree(string id) { return Decrees.Find(d => d != null && d.Id == id); }
        public SpeechDataSO FindSpeech(string id) { return Speeches.Find(s => s != null && s.Id == id); }
        public StealthMissionDataSO FindMission(string id) { return StealthMissions.Find(m => m != null && m.Id == id); }
        public ReformDataSO FindReform(string id) { return Reforms.Find(r => r != null && r.Id == id); }
        public FactionDataSO FindFaction(string id) { return Factions.Find(f => f != null && f.Id == id); }
    }
}
