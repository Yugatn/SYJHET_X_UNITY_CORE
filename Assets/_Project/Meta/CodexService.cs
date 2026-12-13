using System.Collections.Generic;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Meta
{
    // «Кодекс Амбивалентности»: собрание философских тезисов, которые игрок
    // открывает действиями, а не чтением меню. Сервис только слушает шину:
    // реформы, речи, стелс и диссонанс сами сообщают о вехах.
    public sealed class CodexService : ICodexService
    {
        // Порог «трещины в реальности» для тезиса HighDissonance.
        public const float HighDissonanceThreshold = 70f;

        private readonly GameDataCatalogSO _catalog;
        private readonly IEventBus _bus;
        private readonly HashSet<string> _unlocked = new HashSet<string>();
        private readonly List<string> _unlockedOrder = new List<string>();

        public IReadOnlyList<string> UnlockedIds { get { return _unlockedOrder; } }

        public CodexService(IEventBus bus, GameDataCatalogSO catalog)
        {
            _bus = bus;
            _catalog = catalog;
            UnlockByCondition(CodexUnlock.OnStart, false);
            if (_bus != null)
            {
                _bus.Subscribe<ReformEnactedEvent>(e => UnlockByCondition(CodexUnlock.FirstReform, true));
                _bus.Subscribe<ReformExplainedEvent>(e => UnlockByCondition(CodexUnlock.FirstExplanation, true));
                _bus.Subscribe<SpeechPerformedEvent>(OnSpeech);
                _bus.Subscribe<StealthCompletedEvent>(OnStealth);
                _bus.Subscribe<CognitiveDissonanceChangedEvent>(OnDissonance);
            }
        }

        public bool IsUnlocked(string entryId)
        {
            return !string.IsNullOrEmpty(entryId) && _unlocked.Contains(entryId);
        }

        public void Restore(IEnumerable<string> unlockedIds)
        {
            if (unlockedIds == null) return;
            foreach (string id in unlockedIds)
            {
                if (string.IsNullOrEmpty(id) || _unlocked.Contains(id)) continue;
                if (_catalog == null || _catalog.Codex == null || _catalog.Codex.Find(c => c != null && c.Id == id) == null) continue;
                _unlocked.Add(id);
                _unlockedOrder.Add(id);
            }
        }

        private void OnSpeech(SpeechPerformedEvent e)
        {
            SpeechDataSO speech = _catalog != null ? _catalog.FindSpeech(e.SpeechId) : null;
            if (speech != null && speech.IsAmbivalent)
                UnlockByCondition(CodexUnlock.AmbivalentSpeech, true);
        }

        private void OnStealth(StealthCompletedEvent e)
        {
            if (e.Success) UnlockByCondition(CodexUnlock.StealthComplete, true);
        }

        private void OnDissonance(CognitiveDissonanceChangedEvent e)
        {
            // Диссонанс растёт только от необъяснённых противоречий:
            // рост шкалы сам по себе и есть первое противоречие игрока.
            if (e.Delta > 0f) UnlockByCondition(CodexUnlock.FirstContradiction, true);
            if (e.Dissonance >= HighDissonanceThreshold) UnlockByCondition(CodexUnlock.HighDissonance, true);
        }

        private void UnlockByCondition(CodexUnlock condition, bool publish)
        {
            if (_catalog == null || _catalog.Codex == null) return;
            for (int i = 0; i < _catalog.Codex.Count; i++)
            {
                CodexEntryDataSO entry = _catalog.Codex[i];
                if (entry == null || entry.Unlock != condition) continue;
                if (_unlocked.Contains(entry.Id)) continue;
                _unlocked.Add(entry.Id);
                _unlockedOrder.Add(entry.Id);
                if (publish) _bus?.Publish(new CodexUnlockedEvent(entry.Id));
            }
        }
    }
}
