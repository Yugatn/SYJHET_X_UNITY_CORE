using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Stealth.Player
{
    public enum MoveMode { Walk, Run, Sneak, Crouch }

    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerStealthController : MonoBehaviour
    {
        [SerializeField] private StealthSettingsSO _settings;
        [SerializeField] private float _moveInput;

        private Rigidbody2D _body;
        private int _coverCount;
        private int _ambivalentZoneCount;

        public MoveMode Mode { get; set; } = MoveMode.Walk;
        // Амбивалентная зона инвертирует правило укрытия: внутри неё тень
        // выдаёт, а открытое место прячет. Югатн «верит» в обратную реальность.
        public bool InAmbivalentZone { get { return _ambivalentZoneCount > 0; } }
        public bool IsHidden
        {
            get
            {
                if (InAmbivalentZone) return _coverCount == 0;
                return _coverCount > 0;
            }
        }
        public bool IsCrouching { get { return Mode == MoveMode.Crouch; } }
        public IEventBus Bus { get; set; }

        public float CurrentSpeed
        {
            get
            {
                if (_settings == null) return 0f;
                switch (Mode)
                {
                    case MoveMode.Run: return _settings.RunSpeed;
                    case MoveMode.Sneak: return _settings.SneakSpeed;
                    case MoveMode.Crouch: return _settings.CrouchSpeed;
                    default: return _settings.WalkSpeed;
                }
            }
        }

        public float CurrentNoiseRadius
        {
            get
            {
                if (_settings == null || Mathf.Approximately(_moveInput, 0f)) return 0f;
                switch (Mode)
                {
                    case MoveMode.Run: return _settings.RunNoiseRadius;
                    case MoveMode.Sneak: case MoveMode.Crouch: return 0f;
                    default: return _settings.WalkNoiseRadius;
                }
            }
        }

        private void Awake() { _body = GetComponent<Rigidbody2D>(); }

        public void SetMoveInput(float input) { _moveInput = Mathf.Clamp(input, -1f, 1f); }

        private void FixedUpdate()
        {
            if (_body == null) return;
            _body.linearVelocity = new Vector2(_moveInput * CurrentSpeed, _body.linearVelocity.y);
            float radius = CurrentNoiseRadius;
            if (radius > 0f && Bus != null)
                Bus.Publish(new NoiseEvent(transform.position.x, transform.position.y, radius));
        }

        public void EnterCover() { _coverCount++; }
        public void ExitCover() { _coverCount = Mathf.Max(0, _coverCount - 1); }
        public void EnterAmbivalentZone() { _ambivalentZoneCount++; }
        public void ExitAmbivalentZone() { _ambivalentZoneCount = Mathf.Max(0, _ambivalentZoneCount - 1); }
        public void SetSettings(StealthSettingsSO settings) { _settings = settings; }
    }

    public sealed class CoverZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerStealthController player = other.GetComponent<PlayerStealthController>();
            if (player != null) player.EnterCover();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            PlayerStealthController player = other.GetComponent<PlayerStealthController>();
            if (player != null) player.ExitCover();
        }
    }
}

namespace AmbivalentSolipsism.Stealth.Player
{
    // Триггер амбивалентной зоны: реальность внутри работает наоборот.
    // Визуальный маркер зоны ставит StealthBootstrap (полупрозрачный объём).
    public sealed class AmbivalentCoverZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerStealthController player = other.GetComponent<PlayerStealthController>();
            if (player != null) player.EnterAmbivalentZone();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            PlayerStealthController player = other.GetComponent<PlayerStealthController>();
            if (player != null) player.ExitAmbivalentZone();
        }
    }
}
