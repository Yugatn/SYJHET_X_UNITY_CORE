using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Surreal
{
    // Чистая функция уровня искажений: 0 — норма, 1 — UI-глюки (30+),
    // 2 — дубли спрайтов (50+), 3 — фантомные здания (70+).
    // Обратимость: уровень зависит только от текущего диссонанса.
    public static class DistortionCalculator
    {
        public static int Level(float dissonance, DistortionSettingsSO settings)
        {
            if (settings == null) return 0;
            if (dissonance >= settings.PhantomThreshold) return 3;
            if (dissonance >= settings.DuplicateThreshold) return 2;
            if (dissonance >= settings.UiGlitchThreshold) return 1;
            return 0;
        }
    }
}
