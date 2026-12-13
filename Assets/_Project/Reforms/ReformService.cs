using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Reforms
{
    // Центральная механика игры. Противоречие между активной и новой реформой
    // не блокирует принятие: оно создаёт «необъяснённую пару», которая растит
    // диссонанс, пока речь с нужным вектором её не объяснит (PHILOSOPHY §2-3).
    public sealed class ReformService : IReformService
    {
        private sealed class UnexplainedPair
        {
            public string OlderId;
            public string NewerId;
            public string RequiredVector;
        }

        private readonly IEconomyService _economy;
        private readonly GameDataCatalogSO _catalog;
        private readonly IEventBus _bus;
        private readonly CognitiveDissonanceService _dissonance;
        private readonly ReformSettingsSO _settings;
        private readonly HashSet<string> _active = new HashSet<string>();
        private readonly Dictionary<string, float> _enacting = new Dictionary<string, float>();
        private readonly List<UnexplainedPair> _unexplained = new List<UnexplainedPair>();

        public ReformService(IEconomyService economy, GameDataCatalogSO catalog, IEventBus bus,
            CognitiveDissonanceService dissonance, ReformSettingsSO settings)
        {
            _economy = economy; _catalog = catalog; _bus = bus;
            _dissonance = dissonance; _settings = settings;
        }

        public float ProductionMultiplier
        {
            get
            {
                float result = 1f;
                foreach (string id in _active)
                {
                    ReformDataSO data = _catalog != null ? _catalog.FindReform(id) : null;
                    if (data != null) result *= data.ProductionMultiplier;
                }
                return result;
            }
        }

        public int UnexplainedContradictions { get { return _unexplained.Count; } }

        public IReadOnlyList<string> ActiveReformIds { get { return new List<string>(_active); } }

        public bool IsActive(string reformId) { return reformId != null && _active.Contains(reformId); }

        public bool IsEnacting(string reformId) { return reformId != null && _enacting.ContainsKey(reformId); }

        public bool EnactReform(string reformId)
        {
            ReformDataSO data = _catalog != null ? _catalog.FindReform(reformId) : null;
            if (data == null || _economy == null) return false;
            if (_active.Contains(data.Id) || _enacting.ContainsKey(data.Id)) return false;
            for (int i = 0; i < data.Requires.Count; i++)
                if (data.Requires[i] != null && !_active.Contains(data.Requires[i].Id)) return false;
            if (!_economy.CanAfford(ResourceIds.Word, data.CostWord)) return false;
            if (data.CostMetal > 0f && !_economy.CanAfford(ResourceIds.Metal, data.CostMetal)) return false;

            _economy.Spend(ResourceIds.Word, data.CostWord);
            if (data.CostMetal > 0f) _economy.Spend(ResourceIds.Metal, data.CostMetal);

            if (data.EnactmentSeconds > 0f) _enacting[data.Id] = data.EnactmentSeconds;
            else CompleteEnactment(data);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            if (_enacting.Count > 0)
            {
                List<string> done = new List<string>();
                List<string> keys = new List<string>(_enacting.Keys);
                for (int i = 0; i < keys.Count; i++)
                {
                    _enacting[keys[i]] -= deltaTime;
                    if (_enacting[keys[i]] <= 0f) done.Add(keys[i]);
                }
                for (int i = 0; i < done.Count; i++)
                {
                    _enacting.Remove(done[i]);
                    ReformDataSO data = _catalog != null ? _catalog.FindReform(done[i]) : null;
                    if (data != null) CompleteEnactment(data);
                }
            }
            // Медленный распад диссонанса + бонусы активных реформ (Институт Слова).
            float decayPerMinute = _settings != null ? _settings.DissonanceDecayPerMinute : 0f;
            foreach (string id in _active)
            {
                ReformDataSO data = _catalog != null ? _catalog.FindReform(id) : null;
                if (data != null) decayPerMinute += data.DissonanceDecayBonusPerMinute;
            }
            if (_dissonance != null && decayPerMinute > 0f)
                _dissonance.Add(-DissonanceMath.DecayPerSecond(decayPerMinute) * deltaTime);
        }

        public bool TryExplainSpeech(string speechVector)
        {
            if (speechVector == null || _dissonance == null) return false;
            for (int i = 0; i < _unexplained.Count; i++)
            {
                if (_unexplained[i].RequiredVector != speechVector) continue;
                return ExplainPairAt(i, speechVector);
            }
            return false;
        }

        public bool TryExplainSpeechFor(string speechVector, IEnumerable<string> reformIds)
        {
            if (_dissonance == null) return false;
            if (reformIds != null)
            {
                HashSet<string> wanted = new HashSet<string>(reformIds);
                // Сначала — пары, чья новая реформа прямо названа в речи.
                for (int i = 0; i < _unexplained.Count; i++)
                    if (wanted.Contains(_unexplained[i].NewerId)) return ExplainPairAt(i, speechVector);
            }
            return TryExplainSpeech(speechVector);
        }

        private bool ExplainPairAt(int index, string speechVector)
        {
            UnexplainedPair pair = _unexplained[index];
            _unexplained.RemoveAt(index);
            ReformDataSO newer = _catalog != null ? _catalog.FindReform(pair.NewerId) : null;
            float relief = newer != null && newer.Explainability > 0f ? newer.Explainability
                    : (_settings != null ? _settings.DissonanceReliefPerExplanation : 0f);
            _dissonance.Set(CognitiveDissonanceCalculator.AfterExplanation(_dissonance.Dissonance, relief));
            _bus?.Publish(new ReformExplainedEvent(pair.NewerId, speechVector));
            return true;
        }

        public void RestoreActive(IEnumerable<string> reformIds)
        {
            _active.Clear();
            _enacting.Clear();
            _unexplained.Clear();
            if (reformIds == null || _catalog == null) return;
            foreach (string id in reformIds)
                if (id != null && _catalog.FindReform(id) != null) _active.Add(id);
            // Пары восстановленных реформ считаются объяснёнными: истина —
            // восстановленное значение диссонанса из сейва.
        }

        private void CompleteEnactment(ReformDataSO data)
        {
            // Противоречие проверяется в обе стороны: Contradicts может быть
            // указан у любой из двух реформ.
            foreach (string activeId in _active)
            {
                ReformDataSO other = _catalog != null ? _catalog.FindReform(activeId) : null;
                if (other == null) continue;
                bool contradicts = ContainsReform(data.Contradicts, other.Id) || ContainsReform(other.Contradicts, data.Id);
                if (!contradicts) continue;
                _unexplained.Add(new UnexplainedPair
                {
                    OlderId = other.Id,
                    NewerId = data.Id,
                    RequiredVector = data.ExplanationVector.ToString()
                });
                if (_dissonance != null)
                _dissonance.Set(CognitiveDissonanceCalculator.AfterContradiction(_dissonance.Dissonance, data));
            }
            _active.Add(data.Id);
            _bus?.Publish(new ReformEnactedEvent(data.Id));
        }

        private static bool ContainsReform(List<ReformDataSO> list, string id)
        {
            if (list == null) return false;
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && list[i].Id == id) return true;
            return false;
        }
    }
}
