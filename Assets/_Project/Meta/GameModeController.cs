using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;

namespace AmbivalentSolipsism.Meta
{
    // Единственная точка переключения Стратегия <-> Стелс.
    // Режимы не знают друг о друге: только этот контроллер и EventBus.
    public sealed class GameModeController : IGameModeService
    {
        private readonly IEventBus _bus;
        private readonly SceneLoader _scenes;
        private readonly string _strategyScene;
        private readonly string _stealthScene;

        public GameMode CurrentMode { get; private set; } = GameMode.Strategy;

        public GameModeController(IEventBus bus, SceneLoader scenes, string strategyScene, string stealthScene)
        {
            _bus = bus; _scenes = scenes;
            _strategyScene = strategyScene; _stealthScene = stealthScene;
        }

        public void SwitchTo(GameMode mode)
        {
            if (mode == CurrentMode) return;
            CurrentMode = mode;
            _bus?.Publish(new GameModeChangedEvent(mode));
            _scenes?.Load(mode == GameMode.Strategy ? _strategyScene : _stealthScene);
        }

        public void Restore(GameMode mode) { CurrentMode = mode; }
    }
}
