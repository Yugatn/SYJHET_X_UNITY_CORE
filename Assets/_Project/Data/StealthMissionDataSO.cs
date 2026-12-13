using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    public enum StealthTarget { University, FriendApartment, Library }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Стелс-миссия", fileName = "Mission_")]
    public sealed class StealthMissionDataSO : ScriptableObject
    {
        public string Id = "ulyanovsk_memory";
        public string DisplayName = "Ульяновск: Тени Прошлого";
        public StealthTarget Target = StealthTarget.Library;
        public float ResearchSpeedBonusPercent;
        public float WordBonus;
        public float LoyaltyBonusPercent;
        public bool GrantsFreeResearch;
        [TextArea] public string BonusDescription;
    }
}
