using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Meta
{
    public enum CrisisPhase { None, Crisis, Infiltration, Reform, Consolidation }

    // Петля «Кризис -> Проникновение -> Реформа -> Консолидация».
    // Стратегия ставит кризис, стелс его решает, реформа закрепляет итог
    // (и может породить диссонанс), стратегия консолидирует бонус —
    // без прямых ссылок STRATEGY <-> STEALTH.
    public sealed class CrisisLoopController
    {
        private readonly IEventBus _bus;
        private readonly IGameModeService _modes;
        private readonly GameDataCatalogSO _catalog;
        private StealthCompletedEvent _pendingStealth;

        public CrisisPhase Phase { get; private set; } = CrisisPhase.None;
        public string CurrentCrisisId { get; private set; }

        public CrisisLoopController(IEventBus bus, IGameModeService modes, GameDataCatalogSO catalog)
        {
            _bus = bus; _modes = modes; _catalog = catalog;
            if (_bus != null)
            {
                _bus.Subscribe<StealthCompletedEvent>(OnStealthCompleted);
                _bus.Subscribe<ReformEnactedEvent>(OnReformEnacted);
                _bus.Subscribe<GameModeChangedEvent>(OnGameModeChanged);
            }
        }

        public void StartCrisis(string crisisId)
        {
            CurrentCrisisId = crisisId;
            Phase = CrisisPhase.Crisis;
            _bus?.Publish(new CrisisStartedEvent(crisisId));
        }

        // Кнопка «В Ульяновск» в стратегии шлёт только IGameModeService.SwitchTo.
        // Кризис подхватывается автоматически: фаза Crisis пропускается как
        // уже объявленная, проникновение начинается сразу.
        private void OnGameModeChanged(GameModeChangedEvent e)
        {
            if (e.Mode != GameMode.Stealth || Phase != CrisisPhase.None) return;
            CurrentCrisisId = "crisis_ulyanovsk";
            Phase = CrisisPhase.Infiltration;
            _bus?.Publish(new CrisisStartedEvent(CurrentCrisisId));
        }

        public void BeginInfiltration()
        {
            if (Phase != CrisisPhase.Crisis) return;
            Phase = CrisisPhase.Infiltration;
            _modes?.SwitchTo(GameMode.Stealth);
        }

        private void OnStealthCompleted(StealthCompletedEvent e)
        {
            if (Phase != CrisisPhase.Infiltration) return;
            _pendingStealth = e;
            Phase = CrisisPhase.Reform;
            _modes?.SwitchTo(GameMode.Strategy);
        }

        private void OnReformEnacted(ReformEnactedEvent e)
        {
            if (Phase != CrisisPhase.Reform) return;
            Phase = CrisisPhase.Consolidation;
            _bus?.Publish(new ConsolidationStartedEvent(CurrentCrisisId));
            ApplyConsolidationBonus(_pendingStealth);
        }

        private void ApplyConsolidationBonus(StealthCompletedEvent e)
        {
            if (!e.Success || _catalog == null) return;
            StealthMissionDataSO mission = _catalog.FindMission(e.MissionId);
            if (mission == null) return;
            float multiplier = e.Reputation >= 80 ? 2f : (e.Reputation < 30 ? 0f : 1f);
            if (multiplier <= 0f) return;
            if (ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy))
                economy.Add(ResourceIds.Word, mission.WordBonus * multiplier);
        }
    }
}
