using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки реформ", fileName = "ReformSettings")]
    public sealed class ReformSettingsSO : ScriptableObject
    {
        public float DissonanceReliefPerExplanation = 30f;
        public float DissonanceDecayPerMinute = 1f;
        public float DissonancePanicThreshold = 60f;
        public float DissonancePanicPerTick = 1f;
    }
}
