using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Economy;
using UnityEngine;

namespace AmbivalentSolipsism.Strategy.Speeches
{
    public static class PanicCalculator
    {
        public static float Calculate(float food, float hqHealthFraction, EconomySettingsSO settings)
        {
            if (settings == null) return 0f;
            float panic = 0f;
            if (food <= 0f) panic += settings.PanicFoodShortagePerTick;
            if (hqHealthFraction < 0.5f) panic += settings.PanicDroneLeak * (0.5f - hqHealthFraction);
            return panic;
        }

        public static float Clamp(float panic) { return Mathf.Clamp(panic, 0f, 100f); }
    }

    public sealed class PanicService : IPanicService
    {
        private readonly IEventBus _bus;
        private readonly ResourceWallet _wallet;
        private readonly EconomySettingsSO _settings;
        public float Panic { get; private set; }

        public PanicService(IEventBus bus, ResourceWallet wallet, EconomySettingsSO settings)
        {
            _bus = bus; _wallet = wallet; _settings = settings;
        }

        public void Tick(float hqHealthFraction)
        {
            if (_settings == null) return;
            float next = Panic + PanicCalculator.Calculate(_wallet.Get(ResourceIds.Food), hqHealthFraction, _settings);
            next -= _settings.PanicDecayPerTick;
            Set(next);
        }

        public void Add(float delta) { Set(Panic + delta); }

        public void Restore(float panic) { Set(panic); }

        private void Set(float value)
        {
            float clamped = PanicCalculator.Clamp(value);
            if (Mathf.Approximately(clamped, Panic)) return;
            Panic = clamped;
            _bus?.Publish(new PanicChangedEvent(Panic));
        }
    }

    public sealed class SpeechService : ISpeechService
    {
        private readonly ResourceWallet _wallet;
        private readonly GameDataCatalogSO _catalog;
        private readonly IEventBus _bus;
        private readonly PanicService _panic;
        private readonly EconomySettingsSO _settings;
        private readonly Dictionary<string, float> _cooldowns = new Dictionary<string, float>();

        public float Burnout { get; private set; }

        public SpeechService(ResourceWallet wallet, GameDataCatalogSO catalog, IEventBus bus, PanicService panic, EconomySettingsSO settings)
        {
            _wallet = wallet; _catalog = catalog; _bus = bus; _panic = panic; _settings = settings;
        }

        public bool PerformSpeech(string speechId)
        {
            SpeechDataSO data = _catalog != null ? _catalog.FindSpeech(speechId) : null;
            if (data == null) return false;
            if (_cooldowns.TryGetValue(data.Id, out float cd) && cd > 0f) return false;

            float floor = _settings != null ? _settings.BurnoutEffectFloor : 0.4f;
            float effectiveness = Mathf.Lerp(1f, floor, Burnout / 100f);
            float wordGain = data.WordGain * effectiveness;
            _wallet.Add(ResourceIds.Word, wordGain);
            _panic?.Add(data.PanicDelta);
            Burnout = Mathf.Clamp(Burnout + data.BurnoutGain, 0f, 100f);
            _cooldowns[data.Id] = data.CooldownSeconds;
            _bus?.Publish(new SpeechPerformedEvent(data.Id, wordGain));
            // «Слово» объясняет противоречие: речь с нужным вектором снимает диссонанс.
            if (ServiceLocator.TryGet<IReformService>(out IReformService reforms) && reforms != null)
            {
                if (data.ExplainsReforms != null && data.ExplainsReforms.Count > 0)
                {
                    System.Collections.Generic.List<string> ids = new System.Collections.Generic.List<string>();
                    for (int i = 0; i < data.ExplainsReforms.Count; i++)
                        if (data.ExplainsReforms[i] != null) ids.Add(data.ExplainsReforms[i].Id);
                    reforms.TryExplainSpeechFor(data.Vector.ToString(), ids);
                }
                else
                {
                    reforms.TryExplainSpeech(data.Vector.ToString());
                }
                // Амбивалентное обращение удерживает второй вектор и объясняет вторую пару.
                if (data.IsAmbivalent) reforms.TryExplainSpeech(data.SecondaryVector.ToString());
            }
            return true;
        }

        public void Tick(float deltaTime)
        {
            List<string> keys = new List<string>(_cooldowns.Keys);
            for (int i = 0; i < keys.Count; i++)
                if (_cooldowns[keys[i]] > 0f) _cooldowns[keys[i]] -= deltaTime;
            if (_settings != null && Burnout > 0f)
                Burnout = Mathf.Max(0f, Burnout - _settings.BurnoutDecayPerSecond * deltaTime);
        }

        public void RestoreBurnout(float burnout) { Burnout = Mathf.Clamp(burnout, 0f, 100f); }
    }
}
