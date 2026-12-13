using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Reforms
{
    public static class CognitiveDissonanceCalculator
    {
        // Диссонанс растёт только от НЕобъяснённых противоречий и медленно
        // распадается со временем (общество привыкает). Коэффициенты — SO.
        public static float AfterContradiction(float current, ReformDataSO reform)
        {
            float add = reform != null ? reform.DissonanceOnContradiction : 0f;
            return DissonanceMath.Clamp(current + add);
        }

        public static float AfterExplanation(float current, ReformSettingsSO settings)
        {
            float relief = settings != null ? settings.DissonanceReliefPerExplanation : 0f;
            return AfterExplanation(current, relief);
        }

        public static float AfterExplanation(float current, float relief)
        {
            return DissonanceMath.Clamp(current - relief);
        }
    }

    public sealed class CognitiveDissonanceService : ICognitiveDissonanceService
    {
        private readonly IEventBus _bus;
        public float Dissonance { get; private set; }

        public CognitiveDissonanceService(IEventBus bus) { _bus = bus; }

        public void Add(float delta) { Set(Dissonance + delta); }

        public void Restore(float value) { Set(value); }

        internal void Set(float value)
        {
            float clamped = DissonanceMath.Clamp(value);
            if (Mathf.Approximately(clamped, Dissonance)) return;
            float delta = clamped - Dissonance;
            Dissonance = clamped;
            _bus?.Publish(new CognitiveDissonanceChangedEvent(Dissonance, delta));
        }
    }
}
