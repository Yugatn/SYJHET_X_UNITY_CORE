using UnityEngine;

namespace AmbivalentSolipsism.Stealth.Combat
{
    // Слой 5: простая QTE-драка. Окно успеха задаётся настройками уровня,
    // здесь только проверка попадания тайминга в окно.
    public static class FightResolver
    {
        public static bool IsQteSuccess(float elapsed, float windowStart, float windowEnd)
        {
            return elapsed >= windowStart && elapsed <= windowEnd;
        }

        public static float NormalizedTiming(float elapsed, float windowSeconds)
        {
            if (windowSeconds <= 0f) return 1f;
            return Mathf.Clamp01(elapsed / windowSeconds);
        }
    }

    public sealed class DistractionInventory
    {
        private readonly int _max;
        public int Count { get; private set; }
        public DistractionInventory(int max) { _max = Mathf.Max(0, max); }
        public bool TryPickup() { if (Count >= _max) return false; Count++; return true; }
        public bool TryThrow() { if (Count <= 0) return false; Count--; return true; }
    }
}
