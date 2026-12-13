using System;
using System.Collections.Generic;

namespace AmbivalentSolipsism.Core.Save
{
    [Serializable]
    public sealed class ResourceEntry
    {
        public string Id;
        public float Amount;
    }

    [Serializable]
    public sealed class BuildingEntry
    {
        public string DataId;
        public int GridX;
        public int GridY;
        public float Health;
        public bool Constructed;
    }

    [Serializable]
    public sealed class FactionEntry
    {
        public string FactionId;
        public float Influence;
    }

    [Serializable]
    public sealed class SaveData
    {
        public int Version = 2;
        public string Mode = "Strategy";
        public float HQHealth;
        public float Panic;
        public float Burnout;
        public string ActiveDecreeId;
        public int Reputation = 50;
        public string CurrentCrisisId;
        public List<ResourceEntry> Resources = new List<ResourceEntry>();
        public List<BuildingEntry> Buildings = new List<BuildingEntry>();
        public List<string> CompletedMissions = new List<string>();
        public List<string> ActiveReforms = new List<string>();
        public List<FactionEntry> Factions = new List<FactionEntry>();
        public float Dissonance;
        public List<string> CodexUnlocked = new List<string>();
        public string FinalChoiceId;
    }
}
