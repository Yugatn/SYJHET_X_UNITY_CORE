using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using UnityEngine;

namespace AmbivalentSolipsism.Audio
{
    // Звук — только реакция на события EventBus. Игровой логики нет.
    public sealed class AudioService : MonoBehaviour
    {
        [SerializeField] private AudioSource _source;
        [SerializeField] private AudioClip _waveStartedClip;
        [SerializeField] private AudioClip _droneDestroyedClip;
        [SerializeField] private AudioClip _decreeClip;
        [SerializeField] private AudioClip _speechClip;
        [SerializeField] private AudioClip _detectedClip;

        private IEventBus _bus;

        private void Start()
        {
            if (_source == null) _source = gameObject.AddComponent<AudioSource>();
            if (!ServiceLocator.TryGet<IEventBus>(out _bus) || _bus == null) return;
            _bus.Subscribe<WaveStartedEvent>(e => Play(_waveStartedClip));
            _bus.Subscribe<DroneDestroyedEvent>(e => Play(_droneDestroyedClip));
            _bus.Subscribe<DecreeActivatedEvent>(e => Play(_decreeClip));
            _bus.Subscribe<SpeechPerformedEvent>(e => Play(_speechClip));
            _bus.Subscribe<StealthDetectedEvent>(e => Play(_detectedClip));
        }

        private void Play(AudioClip clip)
        {
            if (_source != null && clip != null) _source.PlayOneShot(clip);
        }
    }
}
