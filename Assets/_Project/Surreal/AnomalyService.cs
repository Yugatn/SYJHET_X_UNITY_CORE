using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Services;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AmbivalentSolipsism.Surreal
{
    // Слой 7: аномальный фон и пост-эффекты. Уровень аномалии растёт от «Эха»
    // и двигает вес URP Volume (хроматическая аберрация, виньетка).
    public sealed class AnomalyService : MonoBehaviour
    {
        [SerializeField] private Volume _volume;
        [SerializeField] private float _maxEchoForFullEffect = 100f;

        public float AnomalyLevel { get; private set; }

        private ChromaticAberration _chromatic;
        private Vignette _vignette;

        private void Start()
        {
            if (_volume != null && _volume.profile != null)
            {
                _volume.profile.TryGet(out _chromatic);
                _volume.profile.TryGet(out _vignette);
            }
            Refresh();
        }

        private float _refreshTimer;

        private void Update()
        {
            _refreshTimer -= Time.deltaTime;
            if (_refreshTimer > 0f) return;
            _refreshTimer = 0.25f;
            Refresh();
        }

        private void Refresh()
        {
            if (ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy) && economy != null)
            {
                float echo = economy.Get(ResourceIds.Echo);
                AnomalyLevel = _maxEchoForFullEffect > 0f ? Mathf.Clamp01(echo / _maxEchoForFullEffect) : 0f;
            }
            // Аномалия — рассогласование перспектив: диссонанс искажает
            // реальность наравне с «Эхом» (IMP-003).
            if (ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) && dissonance != null)
                AnomalyLevel = Mathf.Max(AnomalyLevel, Mathf.Clamp01(dissonance.Dissonance / 100f));
            if (_chromatic != null) _chromatic.intensity.value = AnomalyLevel * 0.6f;
            if (_vignette != null) _vignette.intensity.value = 0.2f + AnomalyLevel * 0.4f;
            if (_volume != null) _volume.weight = AnomalyLevel;
        }

        public void RefreshAnomaly() { Refresh(); }
    }
}
