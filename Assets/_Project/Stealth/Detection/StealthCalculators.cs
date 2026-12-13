using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Stealth.Detection
{
    public static class DetectionCalculator
    {
        public static float UpdateMeter(float current, float deltaTime, bool visible, StealthSettingsSO settings)
        {
            if (settings == null) return current;
            float next = visible
                ? current + deltaTime / Mathf.Max(0.01f, settings.DetectionFillSeconds)
                : current - settings.DetectionDecayPerSecond * deltaTime;
            return Mathf.Clamp01(next);
        }

        public static bool IsInVision(Vector2 enemyPos, Vector2 facing, Vector2 targetPos, StealthSettingsSO settings)
        {
            if (settings == null) return false;
            Vector2 toTarget = targetPos - enemyPos;
            if (toTarget.magnitude > settings.VisionRange) return false;
            if (toTarget.sqrMagnitude < 0.0001f) return true;
            float angle = Vector2.Angle(facing, toTarget.normalized);
            return angle <= settings.VisionAngle * 0.5f;
        }
    }

    public static class ReputationCalculator
    {
        public static int Clamp(int value) { return Mathf.Clamp(value, 0, 100); }
        public static int StealthPass(int current, StealthSettingsSO s) { return Clamp(current + (s != null ? s.ReputationStealthPass : 5)); }
        public static int ZoneClear(int current, StealthSettingsSO s) { return Clamp(current + (s != null ? s.ReputationZoneClear : 10)); }
        public static int Fight(int current, StealthSettingsSO s) { return Clamp(current + (s != null ? s.ReputationFight : -10)); }
        public static int Flee(int current, StealthSettingsSO s) { return Clamp(current + (s != null ? s.ReputationFlee : -20)); }
        public static float BonusMultiplier(int reputation, StealthSettingsSO s)
        {
            int dbl = s != null ? s.ReputationDoubleBonusThreshold : 80;
            int fail = s != null ? s.ReputationFailThreshold : 30;
            if (reputation >= dbl) return 2f;
            if (reputation < fail) return 0f;
            return 1f;
        }
    }

    public sealed class ReputationManager
    {
        private readonly StealthSettingsSO _settings;
        private readonly Core.Services.IEventBus _bus;
        public int Reputation { get; private set; }

        public ReputationManager(StealthSettingsSO settings, Core.Services.IEventBus bus)
        {
            _settings = settings;
            _bus = bus;
            Reputation = settings != null ? settings.ReputationStart : 50;
        }

        private void Set(int next)
        {
            int clamped = ReputationCalculator.Clamp(next);
            int delta = clamped - Reputation;
            Reputation = clamped;
            if (delta != 0) _bus?.Publish(new Core.Events.ReputationChangedEvent(Reputation, delta));
        }

        public void OnStealthPass() { Set(ReputationCalculator.StealthPass(Reputation, _settings)); }
        public void OnZoneClear() { Set(ReputationCalculator.ZoneClear(Reputation, _settings)); }
        public void OnFight() { Set(ReputationCalculator.Fight(Reputation, _settings)); }
        public void OnFleeAttempt()
        {
            Set(ReputationCalculator.Flee(Reputation, _settings));
            _bus?.Publish(new Core.Events.FleeAttemptedEvent());
        }
        public void Restore(int value) { Reputation = ReputationCalculator.Clamp(value); }
    }
}
