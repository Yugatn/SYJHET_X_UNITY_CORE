using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Economy;
using AmbivalentSolipsism.Strategy.Speeches;
using UnityEngine;

namespace AmbivalentSolipsism.Strategy.Decrees
{
    public static class TaxCalculator
    {
        // «Кривая напряжения»: ставка даёт «Слово», но растит панику.
        // Коэффициенты — из EconomySettingsSO, здесь только формула.
        public static float WordPerTick(float rate, EconomySettingsSO settings)
        {
            if (settings == null) return 0f;
            return settings.MaxTaxWordPerTick * Mathf.Clamp01(rate / 100f);
        }

        public static float PanicPerTick(float rate, EconomySettingsSO settings)
        {
            if (settings == null) return 0f;
            return settings.MaxTaxPanicPerTick * Mathf.Clamp01(rate / 100f);
        }
    }

    public sealed class TaxService : ITaxService
    {
        private readonly ResourceWallet _wallet;
        private readonly PanicService _panic;
        private readonly EconomySettingsSO _settings;

        public float TaxRate { get; private set; }

        public TaxService(ResourceWallet wallet, PanicService panic, EconomySettingsSO settings)
        {
            _wallet = wallet;
            _panic = panic;
            _settings = settings;
            TaxRate = settings != null ? Mathf.Clamp(settings.StartingTaxRate, 0f, 100f) : 0f;
        }

        public void SetTaxRate(float rate) { TaxRate = Mathf.Clamp(rate, 0f, 100f); }

        public void AdjustTax(float delta) { SetTaxRate(TaxRate + delta); }

        public void Tick()
        {
            _wallet.Add(ResourceIds.Word, TaxCalculator.WordPerTick(TaxRate, _settings));
            _panic?.Add(TaxCalculator.PanicPerTick(TaxRate, _settings));
        }
    }
}
