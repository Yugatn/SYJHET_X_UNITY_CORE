using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки стелса", fileName = "StealthSettings")]
    public sealed class StealthSettingsSO : ScriptableObject
    {
        public float WalkSpeed = 3f;
        public float RunSpeed = 5.5f;
        public float SneakSpeed = 1.6f;
        public float CrouchSpeed = 1.8f;
        public float RunNoiseRadius = 5f;
        public float WalkNoiseRadius = 2f;
        public float VisionRange = 5f;
        public float VisionAngle = 70f;
        public float DetectionFillSeconds = 1.2f;
        public float DetectionDecayPerSecond = 0.5f;
        public float PatrolSpeed = 1.8f;
        public float ChaseSpeed = 3.4f;
        public int MaxDistractionItems = 3;
        public int ReputationStart = 50;
        public int ReputationStealthPass = 5;
        public int ReputationZoneClear = 10;
        public int ReputationFight = -10;
        public int ReputationFlee = -20;
        public int ReputationDoubleBonusThreshold = 80;
        public int ReputationFailThreshold = 30;
    }
}
