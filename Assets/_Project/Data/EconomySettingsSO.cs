using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки экономики", fileName = "EconomySettings")]
    public sealed class EconomySettingsSO : ScriptableObject
    {
        public float TickIntervalSeconds = 1f;
        public int GridWidth = 16;
        public int GridHeight = 12;
        public float PanicFoodShortagePerTick = 2f;
        public float PanicDroneLeak = 8f;
        public float PanicDecayPerTick = 0.5f;
        public float PanicSpeechRelief = 10f;
        public float BurnoutDecayPerSecond = 1f;
        public float BurnoutEffectFloor = 0.4f;
        public float StartingTaxRate = 30f;
        public float TaxStep = 10f;
        public float MaxTaxWordPerTick = 2f;
        public float MaxTaxPanicPerTick = 1.2f;
        public float AirNetworkLinkRange = 7f;
        public float ExclusionSlowFactor = 0.6f;
        public float ExclusionDamagePerSecond = 6f;
        public float ExclusionEnergyPerTowerPerTick = 1f;
        public float RiotPanicThreshold = 80f;
        public float RiotIntervalSeconds = 20f;
        public float RiotDisableSeconds = 15f;
        public float RiotBuildingDamage = 25f;
    }
}
