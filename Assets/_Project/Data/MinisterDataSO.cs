using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    public enum MinisterTrait { Effective, Loyal, Creative }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Министр", fileName = "Minister_")]
    public sealed class MinisterDataSO : ScriptableObject
    {
        public string Id = "minister_economy";
        public string DisplayName = "Министр";
        public string Post = "Экономика";
        public MinisterTrait Trait = MinisterTrait.Effective;
        public float ProductionModifier = 1f;
        public float LoyaltyModifier;
        public float Unpredictability;
    }
}
