using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Meta
{
    // Финальный выбор Акта III — философский, а не только геополитический:
    // симбиоз признаёт субъективность реальности, экспансия навязывает единую
    // волю, изоляция уходит в собственный солипсизм. Доступность и последствия —
    // из FinaleSettingsSO; сервис только проверяет условия и применяет дельты
    // через интерфейсы CORE (экономика, диссонанс, кодекс).
    public sealed class FinaleService : IFinaleService
    {
        private readonly IEventBus _bus;
        private readonly GameDataCatalogSO _catalog;
        private float _maxDissonance;

        public string ChosenId { get; private set; }

        public bool Available
        {
            get
            {
                if (!string.IsNullOrEmpty(ChosenId)) return true;
                FinaleSettingsSO settings = Settings;
                if (settings == null) return false;
                if (_maxDissonance >= settings.DissonanceThreshold) return true;
                return CurrentDissonance() >= settings.DissonanceThreshold;
            }
        }

        public FinaleService(IEventBus bus, GameDataCatalogSO catalog)
        {
            _bus = bus;
            _catalog = catalog;
            if (_bus != null)
                _bus.Subscribe<CognitiveDissonanceChangedEvent>(OnDissonance);
        }

        private FinaleSettingsSO Settings { get { return _catalog != null ? _catalog.FinaleSettings : null; } }

        private void OnDissonance(CognitiveDissonanceChangedEvent e)
        {
            if (e.Dissonance > _maxDissonance) _maxDissonance = e.Dissonance;
        }

        private float CurrentDissonance()
        {
            return ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) && dissonance != null
                ? dissonance.Dissonance : 0f;
        }

        public bool CanChoose(string choiceId)
        {
            if (!Available || !string.IsNullOrEmpty(ChosenId)) return false;
            FinaleSettingsSO settings = Settings;
            FinalChoiceData choice = settings != null ? settings.FindChoice(choiceId) : null;
            if (choice == null) return false;
            if (!ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy) || economy == null) return false;
            if (economy.Get(ResourceIds.Word) < choice.MinWord) return false;
            if (economy.Get(ResourceIds.Echo) < choice.MinEcho) return false;
            if (choice.MinCodexTheses > 0)
            {
                if (!ServiceLocator.TryGet<ICodexService>(out ICodexService codex) || codex == null) return false;
                if (codex.UnlockedIds.Count < choice.MinCodexTheses) return false;
            }
            return true;
        }

        public bool Choose(string choiceId)
        {
            if (!CanChoose(choiceId)) return false;
            FinalChoiceData choice = Settings.FindChoice(choiceId);
            if (ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy) && economy != null)
            {
                if (choice.WordDelta != 0f) economy.Add(ResourceIds.Word, choice.WordDelta);
                if (choice.EchoDelta != 0f) economy.Add(ResourceIds.Echo, choice.EchoDelta);
            }
            if (choice.DissonanceDelta != 0f
                && ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) && dissonance != null)
                dissonance.Add(choice.DissonanceDelta);
            ChosenId = choiceId;
            _bus?.Publish(new FinaleChosenEvent(choiceId));
            return true;
        }

        public void Restore(string chosenId)
        {
            if (string.IsNullOrEmpty(chosenId)) return;
            if (Settings == null || Settings.FindChoice(chosenId) == null) return;
            ChosenId = chosenId;
            FinaleSettingsSO settings = Settings;
            if (settings != null && _maxDissonance < settings.DissonanceThreshold)
                _maxDissonance = settings.DissonanceThreshold;
        }
    }
}
