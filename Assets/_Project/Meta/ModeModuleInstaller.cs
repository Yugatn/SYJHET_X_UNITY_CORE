using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Meta
{
    // Собирает IGameModeService и петлю «Кризис → Проникновение → Реформа →
    // Консолидация». Раньше контроллеры существовали, но никем не создавались:
    // режимы нельзя было переключать из игры. STRATEGY и STEALTH не знают
    // о существовании друг друга — только этот модуль и EventBus.
    [DefaultExecutionOrder(-50)]
    public sealed class ModeModuleInstaller : MonoBehaviour
    {
        [SerializeField] private string _strategyScene = "L01_Strategy_Revolution";
        [SerializeField] private string _stealthScene = "L02_Stealth_Ulyanovsk";

        public CrisisLoopController Crisis { get; private set; }

        private void Start()
        {
            if (!ServiceLocator.TryGet<IEventBus>(out IEventBus bus) || bus == null) return;
            if (!ServiceLocator.TryGet<IGameModeService>(out IGameModeService modes) || modes == null)
            {
                modes = new GameModeController(bus, new SceneLoader(), _strategyScene, _stealthScene);
                ServiceLocator.Register<IGameModeService>(modes);
            }
            if (Crisis == null && ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) && catalog != null)
                Crisis = new CrisisLoopController(bus, modes, catalog);
        }
    }
}
