using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки фракций", fileName = "FactionSettings")]
    public sealed class FactionSettingsSO : ScriptableObject
    {
        // Бонус влияния фракции, чья философская линия совпала с линией реформы
        // («близость к философии лидера» — сверх сдвигов по интересам).
        public float PhilosophyAlignmentBonus = 3f;
    }
}
