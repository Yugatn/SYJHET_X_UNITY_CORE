using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    // Пороги и тайминги искажений реальности от диссонанса (IMP-003).
    // Всё обратимо: ниже порога уровень падает и эффекты исчезают сами.
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки искажений", fileName = "DistortionSettings")]
    public sealed class DistortionSettingsSO : ScriptableObject
    {
        public float UiGlitchThreshold = 30f;
        public float DuplicateThreshold = 50f;
        public float PhantomThreshold = 70f;
        public float UiJitterAmplitude = 2f;
        public float UiJitterFrequency = 13f;
        public float DuplicateIntervalSeconds = 2f;
        public float DuplicateLifetimeSeconds = 1f;
        public float PhantomSpawnIntervalSeconds = 4f;
        public float PhantomLifetimeSeconds = 5f;
    }
}
