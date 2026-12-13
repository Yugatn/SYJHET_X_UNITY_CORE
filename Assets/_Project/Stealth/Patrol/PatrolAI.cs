using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Stealth.Detection;
using AmbivalentSolipsism.Stealth.Player;
using UnityEngine;

namespace AmbivalentSolipsism.Stealth.Patrol
{
    public enum PatrolState { Patrol, Investigate, Chase, Attack }

    public sealed class PatrolAI : MonoBehaviour
    {
        [SerializeField] private string _enemyId = "group_member";
        [SerializeField] private StealthSettingsSO _settings;
        [SerializeField] private Transform[] _waypoints;
        [SerializeField] private PlayerStealthController _player;

        private int _waypointIndex;
        private Vector2 _investigateTarget;
        private bool _hasInvestigateTarget;

        public PatrolState State { get; private set; } = PatrolState.Patrol;
        public float DetectionMeter { get; private set; }
        public IEventBus Bus { get; set; }
        public Vector2 Facing { get; private set; } = Vector2.right;

        // Сброс после драки/отвлечения: патрульный теряет след и возвращается к маршруту.
        public void ResetDetection()
        {
            DetectionMeter = 0f;
            _hasInvestigateTarget = false;
            if (State != PatrolState.Patrol) State = PatrolState.Patrol;
        }

        public void Configure(StealthSettingsSO settings, PlayerStealthController player, IEventBus bus)
        {
            _settings = settings; _player = player; Bus = bus;
            if (Bus != null && isActiveAndEnabled) Bus.Subscribe<NoiseEvent>(OnNoise);
        }

        private void OnEnable() { if (Bus != null) Bus.Subscribe<NoiseEvent>(OnNoise); }
        private void OnDisable() { if (Bus != null) Bus.Unsubscribe<NoiseEvent>(OnNoise); }

        private void OnNoise(NoiseEvent e)
        {
            Vector2 noisePos = new Vector2(e.X, e.Y);
            if (Vector2.Distance(transform.position, noisePos) > e.Radius) return;
            _investigateTarget = noisePos;
            _hasInvestigateTarget = true;
            if (State == PatrolState.Patrol) State = PatrolState.Investigate;
        }

        private void Update()
        {
            if (_settings == null) return;
            bool visible = false;
            if (_player != null && !_player.IsHidden)
                visible = DetectionCalculator.IsInVision(transform.position, Facing, _player.transform.position, _settings);

            DetectionMeter = DetectionCalculator.UpdateMeter(DetectionMeter, Time.deltaTime, visible, _settings);
            if (DetectionMeter >= 1f && State != PatrolState.Chase)
            {
                State = PatrolState.Chase;
                Bus?.Publish(new StealthDetectedEvent(_enemyId));
            }

            switch (State)
            {
                case PatrolState.Patrol: TickPatrol(); break;
                case PatrolState.Investigate: TickInvestigate(); break;
                case PatrolState.Chase: TickChase(); break;
            }
        }

        private void MoveToward(Vector2 target, float speed)
        {
            Vector2 pos = transform.position;
            Vector2 delta = target - pos;
            if (delta.magnitude < 0.1f) return;
            Facing = delta.normalized.x >= 0f ? Vector2.right : Vector2.left;
            transform.position = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        }

        private void TickPatrol()
        {
            if (_waypoints == null || _waypoints.Length == 0) return;
            Vector2 target = _waypoints[_waypointIndex].position;
            MoveToward(target, _settings.PatrolSpeed);
            if (Vector2.Distance(transform.position, target) < 0.15f)
                _waypointIndex = (_waypointIndex + 1) % _waypoints.Length;
        }

        private void TickInvestigate()
        {
            if (!_hasInvestigateTarget) { State = PatrolState.Patrol; return; }
            MoveToward(_investigateTarget, _settings.PatrolSpeed);
            if (Vector2.Distance(transform.position, _investigateTarget) < 0.2f)
            { _hasInvestigateTarget = false; State = PatrolState.Patrol; }
        }

        private void TickChase()
        {
            if (_player == null) { State = PatrolState.Patrol; return; }
            MoveToward(_player.transform.position, _settings.ChaseSpeed);
            if (Vector2.Distance(transform.position, _player.transform.position) < 0.5f)
            {
                State = PatrolState.Attack;
                Bus?.Publish(new FightStartedEvent(_enemyId));
            }
            if (DetectionMeter <= 0f) State = PatrolState.Patrol;
        }
    }
}
