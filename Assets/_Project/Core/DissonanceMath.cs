namespace AmbivalentSolipsism.Core
{
    // Чистая математика диссонанса на примитивах: CORE не зависит от DATA,
    // коэффициенты приходят из ReformSettingsSO вызывающим кодом.
    public static class DissonanceMath
    {
        public static float Clamp(float value) { return value < 0f ? 0f : (value > 100f ? 100f : value); }

        public static float PanicPerTick(float dissonance, float threshold, float perTick)
        {
            return dissonance > threshold ? perTick : 0f;
        }

        public static float DecayPerSecond(float decayPerMinute) { return decayPerMinute / 60f; }
    }
}
