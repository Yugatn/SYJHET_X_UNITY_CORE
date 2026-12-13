using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Указ", fileName = "Decree_")]
    public sealed class DecreeDataSO : ScriptableObject
    {
        public string Id = "free_market";
        public string DisplayName = "Свободный рынок";
        [TextArea] public string Description;
        public float CostWord = 10f;
        public float DurationSeconds = 120f;
        public string ExclusiveGroup = "economy";
        public float ProductionMultiplier = 1.25f;
        public float PanicDelta;
        public float LoyaltyDelta;
        public float EcologyDelta;
        public bool HasMediaPlacement;
        [TextArea] public string MediaPlacementNote;
        public float DelayedEcologyPerMinute;
        public float DelayedPanicPerMinute;
        public string RiskEventId;
    }
}
