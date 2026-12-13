using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Decrees;
using AmbivalentSolipsism.Strategy.Speeches;

namespace AmbivalentSolipsism.Strategy.Social
{
    // Слой 2: отложенные последствия социальных реформ. Пример — указ
    // «Раздельный сбор мусора + реформа СМИ»: пока указ активен, экология
    // растёт, а паника медленно падает (Product Placement работает по тикам).
    // Коэффициенты — в DecreeDataSO (Delayed*PerMinute), кода баланса здесь нет.
    public sealed class SocialReformService
    {
        private readonly IEventBus _bus;
        private readonly DecreeService _decrees;
        private readonly PanicService _panic;

        public float Ecology { get; private set; }

        public SocialReformService(IEventBus bus, DecreeService decrees, PanicService panic)
        {
            _bus = bus;
            _decrees = decrees;
            _panic = panic;
        }

        public void ApplyImmediate(DecreeDataSO decree)
        {
            if (decree == null) return;
            Ecology += decree.EcologyDelta;
            if (decree.HasMediaPlacement)
                _bus?.Publish(new DecreeActivatedEvent(decree.Id + ":media_placement"));
        }

        public void Tick(float deltaTime)
        {
            DecreeDataSO active = _decrees != null ? _decrees.Active : null;
            if (active == null || deltaTime <= 0f) return;
            float minutes = deltaTime / 60f;
            Ecology += active.DelayedEcologyPerMinute * minutes;
            if (active.DelayedPanicPerMinute != 0f)
                _panic?.Add(active.DelayedPanicPerMinute * minutes);
        }

        public void RestoreEcology(float value) { Ecology = value; }
    }
}
