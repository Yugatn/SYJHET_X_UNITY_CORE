using System;
using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Stealth.Combat;
using AmbivalentSolipsism.Stealth.Detection;
using AmbivalentSolipsism.Stealth.Patrol;
using AmbivalentSolipsism.Stealth.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AmbivalentSolipsism.Stealth
{
    // Точка входа стелс-сцены «Ульяновск: Тени Прошлого».
    // Уровень собирается процедурными квадами (как в стратегии): три зоны
    // «Дворы → Рынок → Финал», по одному патрулю на зону, три цели в финале.
    // Побег запрещён: левая стена закрыта, попытка уйти бьёт по репутации.
    // Все числа баланса — из StealthSettingsSO каталога, здесь только раскладка.
    public sealed class StealthBootstrap : MonoBehaviour, IStealthService
    {
        [SerializeField] private GameDataCatalogSO _catalog;
        [SerializeField] private Camera _camera;
        [SerializeField] private string _missionId = "ulyanovsk_memory";

        private static readonly string[] ZoneNames = { "Дворы", "Рынок", "Финал: Тени Прошлого" };

        private IEventBus _bus;
        private StealthSettingsSO _settings;
        private StealthMissionDataSO _mission;
        private PlayerStealthController _player;
        private ReputationManager _reputation;
        private DistractionInventory _distractions;
        private readonly List<PatrolAI> _patrols = new List<PatrolAI>();
        private readonly Dictionary<string, PatrolAI> _patrolById = new Dictionary<string, PatrolAI>();
        private readonly Dictionary<PatrolAI, float> _disabledPatrols = new Dictionary<PatrolAI, float>();

        private int _zoneIndex;
        private float _facing = 1f;
        private bool _crouchToggle;
        private float _fleeCooldown;
        private float _qteElapsed = -1f;
        private PatrolAI _qtePatrol;
        private GameObject _finalCover;

        public int ZoneIndex { get { return _zoneIndex; } }
        public int Reputation { get { return _reputation != null ? _reputation.Reputation : 0; } }
        public float MaxDetection { get; private set; }
        public bool MissionCompleted { get; private set; }
        public bool LastSuccess { get; private set; }
        public string CurrentZoneName { get { return ZoneNames[Mathf.Clamp(_zoneIndex, 0, ZoneNames.Length - 1)]; } }

        private void Awake()
        {
            if (!ServiceLocator.TryGet<IEventBus>(out _bus) || _bus == null)
            {
                _bus = new EventBus();
                ServiceLocator.Register<IEventBus>(_bus);
            }
            if (_catalog == null && ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO located) && located != null)
                _catalog = located;
            if (_catalog == null)
            {
                Debug.LogError("StealthBootstrap: не назначен GameDataCatalogSO.");
                enabled = false;
                return;
            }
            ServiceLocator.Register<IStealthService>(this);

            _settings = _catalog.StealthSettings;
            _mission = _catalog.FindMission(_missionId);
            if (_mission != null) _missionId = _mission.Id;
            _reputation = new ReputationManager(_settings, _bus);
            _distractions = new DistractionInventory(_settings != null ? _settings.MaxDistractionItems : 3);

            BuildLevel();
            _bus.Subscribe<FightStartedEvent>(OnFightStarted);
        }

        private void OnDestroy()
        {
            if (_bus != null) _bus.Unsubscribe<FightStartedEvent>(OnFightStarted);
            ServiceLocator.Unregister<IStealthService>();
        }

        // ------------------------------------------------------------------
        // Раскладка уровня (координаты — левел-дизайн, не баланс).
        // ------------------------------------------------------------------
        private void BuildLevel()
        {
            CreateQuad("Backdrop", new Vector3(5f, 4f, 2f), new Vector2(42f, 16f), new Color(0.05f, 0.06f, 0.10f, 1f), false);
            GameObject ground = CreateQuad("Ground", new Vector3(5f, -0.5f, 0f), new Vector2(36f, 1f), new Color(0.16f, 0.16f, 0.19f, 1f), true);
            ground.GetComponent<BoxCollider2D>().size = Vector2.one;

            GameObject leftWall = CreateQuad("NoEscapeWall", new Vector3(-11f, 3f, 0f), new Vector2(1f, 8f), new Color(0.35f, 0.12f, 0.12f, 1f), true);
            leftWall.GetComponent<BoxCollider2D>().size = Vector2.one;
            GameObject rightWall = CreateQuad("FarWall", new Vector3(22f, 3f, 0f), new Vector2(1f, 8f), new Color(0.20f, 0.20f, 0.24f, 1f), true);
            rightWall.GetComponent<BoxCollider2D>().size = Vector2.one;

            BuildPlayer();
            BuildPatrol("yard_guard", new Vector2(-6.5f, 0.6f), new Vector2(-1.5f, 0.6f));
            BuildPatrol("market_guard", new Vector2(2f, 0.6f), new Vector2(8f, 0.6f));
            BuildPatrol("final_guard", new Vector2(12.5f, 0.6f), new Vector2(19f, 0.6f));

            BuildCover("Cover_Yards", -4f);
            BuildCover("Cover_Market", 5.5f);
            _finalCover = BuildCover("Cover_Final", 13.5f);
            BuildAmbivalentZone(17.5f);
            BuildCover("Cover_AmbivalentInside", 19.2f);

            BuildTarget(StealthTarget.University, 15.3f, new Color(0.35f, 0.55f, 0.95f, 1f));
            BuildTarget(StealthTarget.FriendApartment, 17.5f, new Color(0.95f, 0.55f, 0.65f, 1f));
            BuildTarget(StealthTarget.Library, 20.2f, new Color(0.95f, 0.85f, 0.45f, 1f));

            // При высоком диссонансе часть реальности «не существует» (IMP-005):
            // финальное укрытие исчезает. Обратимо при следующей загрузке сцены.
            if (_finalCover != null
                && ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) && dissonance != null
                && _catalog.DistortionSettings != null
                && dissonance.Dissonance >= _catalog.DistortionSettings.PhantomThreshold)
            {
                _finalCover.SetActive(false);
                Debug.Log("StealthBootstrap: диссонанс высок — финальное укрытие не существует.");
            }

            if (_camera == null) _camera = Camera.main;
        }

        private void BuildPlayer()
        {
            GameObject go = CreateQuad("Yugatn", new Vector3(-8.5f, 0.7f, 0f), new Vector2(0.7f, 1.2f), new Color(0.75f, 0.85f, 1f, 1f), false);
            BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 2.5f;
            body.freezeRotation = true;
            _player = go.AddComponent<PlayerStealthController>();
            _player.SetSettings(_settings);
            _player.Bus = _bus;
        }

        private void BuildPatrol(string enemyId, Vector2 a, Vector2 b)
        {
            GameObject go = CreateQuad("Patrol_" + enemyId, new Vector3(a.x, a.y, 0f), new Vector2(0.7f, 1.1f), new Color(0.95f, 0.45f, 0.30f, 1f), false);
            Transform wpA = CreateWaypoint("WP_" + enemyId + "_A", a);
            Transform wpB = CreateWaypoint("WP_" + enemyId + "_B", b);
            PatrolAI patrol = go.AddComponent<PatrolAI>();
            SerializedPatrol(patrol, enemyId, new[] { wpA, wpB });
            patrol.Configure(_settings, _player, _bus);
            _patrols.Add(patrol);
            _patrolById[enemyId] = patrol;
        }

        // Поле _enemyId и waypoints приватны в PatrolAI: выставляем рефлексией
        // только при сборке уровня, рантайм-логику это не трогает.
        private static void SerializedPatrol(PatrolAI patrol, string enemyId, Transform[] waypoints)
        {
            System.Reflection.FieldInfo idField = typeof(PatrolAI).GetField("_enemyId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (idField != null) idField.SetValue(patrol, enemyId);
            System.Reflection.FieldInfo wpField = typeof(PatrolAI).GetField("_waypoints", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (wpField != null) wpField.SetValue(patrol, waypoints);
        }

        private Transform CreateWaypoint(string name, Vector2 pos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            return go.transform;
        }

        private GameObject BuildCover(string name, float x)
        {
            GameObject go = CreateQuad(name, new Vector3(x, 0.8f, -0.5f), new Vector2(1.8f, 1.6f), new Color(0.20f, 0.32f, 0.22f, 0.85f), false);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.size = Vector2.one;
            trigger.isTrigger = true;
            go.AddComponent<CoverZone>();
            return go;
        }

        private void BuildAmbivalentZone(float centerX)
        {
            GameObject go = CreateQuad("AmbivalentZone", new Vector3(centerX, 1.8f, -1f), new Vector2(7f, 3.6f), new Color(0.62f, 0.30f, 0.90f, 0.16f), false);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.size = Vector2.one;
            trigger.isTrigger = true;
            go.AddComponent<AmbivalentCoverZone>();
        }

        private void BuildTarget(StealthTarget target, float x, Color color)
        {
            GameObject go = CreateQuad("Target_" + target, new Vector3(x, 0.9f, -0.5f), new Vector2(1.3f, 1.8f), color, false);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.size = Vector2.one;
            trigger.isTrigger = true;
            StealthTargetZone zone = go.AddComponent<StealthTargetZone>();
            zone.Target = target;
            zone.OnEnter = CompleteMission;
        }

        private GameObject CreateQuad(string name, Vector3 position, Vector2 scale, Color color, bool withCollider)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = position;
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = StealthQuadSprite.Sprite;
            renderer.color = color;
            if (withCollider) go.AddComponent<BoxCollider2D>();
            return go;
        }

        // ------------------------------------------------------------------
        // Ход миссии.
        // ------------------------------------------------------------------
        private void Update()
        {
            if (_player == null) return;
            ReadInput();
            TickZones();
            TickFlee();
            TickFightQte();
            TickDisabledPatrols();
            TickCamera();
            float max = 0f;
            for (int i = 0; i < _patrols.Count; i++)
                if (_patrols[i] != null && _patrols[i].isActiveAndEnabled)
                    max = Mathf.Max(max, _patrols[i].DetectionMeter);
            MaxDetection = max;
        }

        private void ReadInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            float input = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input += 1f;
            _player.SetMoveInput(input);
            if (!Mathf.Approximately(input, 0f)) _facing = Mathf.Sign(input);

            if (kb.cKey.wasPressedThisFrame) _crouchToggle = !_crouchToggle;
            if (kb.leftShiftKey.isPressed) _player.Mode = MoveMode.Run;
            else if (kb.leftCtrlKey.isPressed) _player.Mode = MoveMode.Sneak;
            else if (_crouchToggle) _player.Mode = MoveMode.Crouch;
            else _player.Mode = MoveMode.Walk;

            if (kb.qKey.wasPressedThisFrame && _distractions.TryThrow())
                _bus?.Publish(new NoiseEvent(_player.transform.position.x + _facing * 3f, _player.transform.position.y,
                    _settings != null ? _settings.RunNoiseRadius : 5f));

            if (_qteElapsed >= 0f && kb.eKey.wasPressedThisFrame)
                ResolveFight(FightResolver.IsQteSuccess(_qteElapsed, 0.15f, 0.9f));
        }

        private void TickZones()
        {
            float x = _player.transform.position.x;
            int zone = x < 0f ? 0 : (x < 10f ? 1 : 2);
            if (zone == _zoneIndex) return;
            bool forward = zone > _zoneIndex;
            _zoneIndex = zone;
            if (forward && !MissionCompleted) _reputation.OnZoneClear();
        }

        private void TickFlee()
        {
            _fleeCooldown -= Time.deltaTime;
            if (_player.transform.position.x > -10.05f || _fleeCooldown > 0f) return;
            _fleeCooldown = 3f;
            if (!MissionCompleted) _reputation.OnFleeAttempt();
        }

        private void OnFightStarted(FightStartedEvent e)
        {
            if (_qteElapsed >= 0f || MissionCompleted) return;
            _qteElapsed = 0f;
            _qtePatrol = _patrolById.TryGetValue(e.EnemyId, out PatrolAI patrol) ? patrol : null;
        }

        private void TickFightQte()
        {
            if (_qteElapsed < 0f) return;
            _qteElapsed += Time.deltaTime;
            if (_qteElapsed > 0.9f) ResolveFight(false);
        }

        private void ResolveFight(bool qteSuccess)
        {
            _qteElapsed = -1f;
            if (!qteSuccess) _reputation.OnFight();
            if (_qtePatrol != null)
            {
                _qtePatrol.ResetDetection();
                _qtePatrol.gameObject.SetActive(false);
                _disabledPatrols[_qtePatrol] = 5f;
            }
            _qtePatrol = null;
        }

        private void TickDisabledPatrols()
        {
            if (_disabledPatrols.Count == 0) return;
            var keys = new List<PatrolAI>(_disabledPatrols.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                PatrolAI patrol = keys[i];
                float left = _disabledPatrols[patrol] - Time.deltaTime;
                if (left > 0f) { _disabledPatrols[patrol] = left; continue; }
                _disabledPatrols.Remove(patrol);
                if (patrol != null) { patrol.gameObject.SetActive(true); patrol.ResetDetection(); }
            }
        }

        private void TickCamera()
        {
            if (_camera == null || _player == null) return;
            Vector3 pos = _camera.transform.position;
            float targetX = Mathf.Clamp(_player.transform.position.x, -2f, 14f);
            pos.x = Mathf.Lerp(pos.x, targetX, 1f - Mathf.Exp(-6f * Time.deltaTime));
            pos.y = 2.2f;
            pos.z = -10f;
            _camera.transform.position = pos;
        }

        private void CompleteMission(StealthTarget target)
        {
            if (MissionCompleted || _mission == null) return;
            MissionCompleted = true;
            LastSuccess = ReputationCalculator.BonusMultiplier(Reputation, _settings) >= 1f;
            _bus?.Publish(new StealthCompletedEvent(_missionId, LastSuccess, Reputation));
        }

        // Кнопка «Уйти» в HUD: миссия не засчитывается, репутация падает,
        // петля кризиса остаётся ждать настоящего проникновения.
        public void AttemptFlee()
        {
            if (!MissionCompleted) _reputation.OnFleeAttempt();
            if (ServiceLocator.TryGet<IGameModeService>(out IGameModeService modes) && modes != null)
                modes.SwitchTo(GameMode.Strategy);
        }
    }

    // Триггер цели в финале: касание игроком завершает миссию выбором стороны.
    public sealed class StealthTargetZone : MonoBehaviour
    {
        public StealthTarget Target;
        public Action<StealthTarget> OnEnter;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerStealthController>() != null && OnEnter != null)
                OnEnter(Target);
        }
    }

    // Белый спрайт 1x1 для процедурных квадов (стелс не ссылается на STRATEGY.View).
    public static class StealthQuadSprite
    {
        private static Sprite _sprite;

        public static Sprite Sprite
        {
            get
            {
                if (_sprite != null) return _sprite;
                Texture2D texture = new Texture2D(1, 1);
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                _sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
                return _sprite;
            }
        }
    }
}
