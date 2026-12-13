using System.Collections.Generic;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Save;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Meta
{
    // Фракции как философские позиции (IMP-004). Реформа двигает влияние двумя
    // путями: сдвиги по интересам (ReformDataSO.FactionShifts) и близость
    // философии: фракция, чья линия совпала с линией реформы, получает бонус.
    public sealed class FactionService : IFactionService
    {
        private readonly IEventBus _bus;
        private readonly GameDataCatalogSO _catalog;
        private readonly FactionSettingsSO _settings;
        private readonly Dictionary<string, float> _influence = new Dictionary<string, float>();

        public FactionService(IEventBus bus, GameDataCatalogSO catalog, FactionSettingsSO settings)
        {
            _bus = bus; _catalog = catalog; _settings = settings;
            if (_catalog != null)
                for (int i = 0; i < _catalog.Factions.Count; i++)
                    if (_catalog.Factions[i] != null) _influence[_catalog.Factions[i].Id] = _catalog.Factions[i].StartingInfluence;
            if (_bus != null) _bus.Subscribe<ReformEnactedEvent>(OnReformEnacted);
        }

        public float GetInfluence(string factionId)
        {
            return factionId != null && _influence.TryGetValue(factionId, out float value) ? value : 0f;
        }

        public void ApplyShift(string factionId, float delta)
        {
            if (factionId == null || delta == 0f) return;
            float next = Mathf.Clamp(GetInfluence(factionId) + delta, 0f, 100f);
            float applied = next - GetInfluence(factionId);
            if (Mathf.Approximately(applied, 0f)) return;
            _influence[factionId] = next;
            _bus?.Publish(new FactionInfluenceChangedEvent(factionId, next, applied));
        }

        public List<FactionEntry> CaptureEntries()
        {
            List<FactionEntry> entries = new List<FactionEntry>();
            foreach (KeyValuePair<string, float> pair in _influence)
                entries.Add(new FactionEntry { FactionId = pair.Key, Influence = pair.Value });
            return entries;
        }

        public void Restore(IEnumerable<FactionEntry> entries)
        {
            if (entries == null) return;
            foreach (FactionEntry entry in entries)
                if (entry != null && entry.FactionId != null)
                    _influence[entry.FactionId] = Mathf.Clamp(entry.Influence, 0f, 100f);
        }

        private void OnReformEnacted(ReformEnactedEvent e)
        {
            ReformDataSO reform = _catalog != null ? _catalog.FindReform(e.ReformId) : null;
            if (reform == null) return;
            for (int i = 0; i < reform.FactionShifts.Count; i++)
                if (reform.FactionShifts[i] != null) ApplyShift(reform.FactionShifts[i].FactionId, reform.FactionShifts[i].Delta);
            float bonus = _settings != null ? _settings.PhilosophyAlignmentBonus : 0f;
            if (bonus == 0f || _catalog == null) return;
            for (int i = 0; i < _catalog.Factions.Count; i++)
            {
                FactionDataSO faction = _catalog.Factions[i];
                if (faction != null && faction.Philosophy == reform.Philosophy) ApplyShift(faction.Id, bonus);
            }
        }
    }
}
