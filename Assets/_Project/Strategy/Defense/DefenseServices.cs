using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Construction;
using AmbivalentSolipsism.Strategy.Economy;
using UnityEngine;

namespace AmbivalentSolipsism.Strategy.Defense
{
    public sealed class Headquarters
    {
        private readonly IEventBus _bus;
        public float MaxHealth { get; private set; }
        public float Health { get; private set; }
        public bool IsDestroyed { get { return Health <= 0f; } }
        public float BurnDps { get; private set; }
        public float BurnRemaining { get; private set; }

        public void ApplyBurn(float dps, float durationSeconds)
        {
            if (dps <= 0f || durationSeconds <= 0f) return;
            BurnDps = Mathf.Max(BurnDps, dps);
            BurnRemaining = Mathf.Max(BurnRemaining, durationSeconds);
        }

        public void TickBurn(float deltaTime)
        {
            if (BurnRemaining <= 0f || IsDestroyed) return;
            BurnRemaining -= deltaTime;
            Damage(BurnDps * deltaTime);
            if (BurnRemaining <= 0f) BurnDps = 0f;
        }

        public Headquarters(IEventBus bus, float maxHealth)
        {
            _bus = bus;
            MaxHealth = maxHealth > 0f ? maxHealth : 100f;
            Health = MaxHealth;
            Publish();
        }

        public void Damage(float amount)
        {
            if (IsDestroyed || amount <= 0f) return;
            Health = Mathf.Max(0f, Health - amount);
            Publish();
            if (IsDestroyed) _bus?.Publish(new HQDestroyedEvent());
        }

        public void Restore(float health)
        {
            Health = Mathf.Clamp(health, 0f, MaxHealth);
            Publish();
        }

        private void Publish() { _bus?.Publish(new HQHealthChangedEvent(Health, MaxHealth)); }
    }

    public sealed class DroneInstance
    {
        public DroneDataSO Data { get; }
        public Vector2 Position;
        public float Health;
        public float SpeedMultiplier = 1f;
        public bool IsAlive { get { return Health > 0f; } }

        public DroneInstance(DroneDataSO data, Vector2 start)
        {
            Data = data;
            Position = start;
            Health = data != null ? data.MaxHealth : 1f;
        }

        public void TakeDamage(float amount) { Health -= amount; }
    }

    public sealed class WaveService
    {
        private readonly IEventBus _bus;
        private readonly List<DroneInstance> _active = new List<DroneInstance>();
        private readonly Queue<DroneDataSO> _spawnQueue = new Queue<DroneDataSO>();
        private WaveDataSO _wave;
        private float _delayTimer;
        private float _spawnTimer;
        private float _spawnInterval = 1f;
        private bool _waveActive;

        public IReadOnlyList<DroneInstance> ActiveDrones { get { return _active; } }
        public bool WaveInProgress { get { return _waveActive || _spawnQueue.Count > 0; } }
        public int CurrentWaveNumber { get { return _wave != null ? _wave.WaveNumber : 0; } }

        public WaveService(IEventBus bus) { _bus = bus; }

        public void StartWave(WaveDataSO wave)
        {
            if (wave == null) return;
            _wave = wave;
            _spawnQueue.Clear();
            float interval = 1f;
            foreach (WaveEntry entry in wave.Entries)
            {
                if (entry == null || entry.Drone == null) continue;
                interval = entry.SpawnIntervalSeconds;
                for (int i = 0; i < entry.Count; i++) _spawnQueue.Enqueue(entry.Drone);
            }
            _spawnInterval = Mathf.Max(0.1f, interval);
            _delayTimer = wave.DelayBeforeWaveSeconds;
            _spawnTimer = 0f;
            _waveActive = true;
            _bus?.Publish(new WaveStartedEvent(wave.WaveNumber));
        }

        public void Tick(float deltaTime, Vector2 spawnPoint, Vector2 hqPosition, Headquarters hq)
        {
            if (_waveActive && _delayTimer > 0f) { _delayTimer -= deltaTime; }
            else if (_spawnQueue.Count > 0)
            {
                _spawnTimer -= deltaTime;
                if (_spawnTimer <= 0f)
                {
                    _spawnTimer = _spawnInterval;
                    _active.Add(new DroneInstance(_spawnQueue.Dequeue(), spawnPoint));
                }
            }

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                DroneInstance drone = _active[i];
                if (!drone.IsAlive) { _active.RemoveAt(i); continue; }
                Vector2 toHq = hqPosition - drone.Position;
                if (toHq.magnitude <= 0.35f)
                {
                    if (drone.Data.Kind == DroneKind.Flame)
                        hq?.ApplyBurn(drone.Data.BurnDps, drone.Data.BurnDurationSeconds);
                    hq?.Damage(drone.Data.DamageToHQ);
                    _bus?.Publish(new DroneReachedHQEvent(drone.Data.Id, drone.Data.DamageToHQ));
                    _active.RemoveAt(i);
                    continue;
                }
                drone.Position += toHq.normalized * drone.Data.Speed * drone.SpeedMultiplier * deltaTime;
                drone.SpeedMultiplier = 1f;
            }

            if (_waveActive && _spawnQueue.Count == 0 && _active.Count == 0)
            {
                _waveActive = false;
                _bus?.Publish(new WaveClearedEvent(CurrentWaveNumber));
            }
        }

        public void Kill(DroneInstance drone, ResourceWallet wallet)
        {
            if (drone == null || !_active.Contains(drone)) return;
            wallet?.Add(drone.Data.Reward);
            _active.Remove(drone);
            _bus?.Publish(new DroneDestroyedEvent(drone.Data.Id));
        }

        public void Clear() { _active.Clear(); _spawnQueue.Clear(); _waveActive = false; }
    }

    public static class DroneDamageCalculator
    {
        public static float EffectiveDamage(float damage, float resistance, bool focused)
        {
            if (focused) return damage;
            float r = Mathf.Clamp01(resistance);
            return damage * (1f - r);
        }
    }

    public sealed class DefenseService
    {
        private readonly ConstructionService _construction;
        private readonly WaveService _waves;
        private readonly ResourceWallet _wallet;
        private readonly Dictionary<BuildingInstance, float> _cooldowns = new Dictionary<BuildingInstance, float>();
        private readonly List<ScarZone> _scars = new List<ScarZone>();

        public DroneInstance FocusTarget { get; set; }
        public IReadOnlyList<ScarZone> Scars { get { return _scars; } }

        public sealed class ScarZone
        {
            public Vector2 Position;
            public float Remaining;
            public float Radius;
        }

        public DefenseService(ConstructionService construction, WaveService waves, ResourceWallet wallet)
        {
            _construction = construction; _waves = waves; _wallet = wallet;
        }

        private bool IsScarred(Vector2 towerPos)
        {
            for (int i = 0; i < _scars.Count; i++)
                if (Vector2.Distance(towerPos, _scars[i].Position) <= _scars[i].Radius) return true;
            return false;
        }

        public void Tick(float deltaTime, GridMap grid)
        {
            for (int i = _scars.Count - 1; i >= 0; i--)
            {
                _scars[i].Remaining -= deltaTime;
                if (_scars[i].Remaining <= 0f) _scars.RemoveAt(i);
            }
            if (FocusTarget != null && !FocusTarget.IsAlive) FocusTarget = null;

            IReadOnlyList<BuildingInstance> buildings = _construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance tower = buildings[i];
                if (!tower.IsOperational || tower.Data == null || !tower.Data.IsAirDefense) continue;
                _cooldowns.TryGetValue(tower, out float cooldown);
                cooldown -= deltaTime;
                if (cooldown > 0f) { _cooldowns[tower] = cooldown; continue; }

                Vector3 towerPos3 = grid.CellToWorld(tower.GridPosition);
                Vector2 towerPos = new Vector2(towerPos3.x, towerPos3.y);
                DroneInstance target = null;
                IReadOnlyList<DroneInstance> drones = _waves.ActiveDrones;

                if (FocusTarget != null && drones.Contains(FocusTarget)
                    && Vector2.Distance(FocusTarget.Position, towerPos) <= tower.Data.AttackRange)
                    target = FocusTarget;

                if (target == null)
                {
                    for (int d = 0; d < drones.Count; d++)
                    {
                        if (Vector2.Distance(drones[d].Position, towerPos) <= tower.Data.AttackRange)
                        { target = drones[d]; break; }
                    }
                }
                if (target == null) { _cooldowns[tower] = 0.1f; continue; }

                float cooldownSeconds = tower.Data.AttackIntervalSeconds * (IsScarred(towerPos) ? 1.5f : 1f);
                _cooldowns[tower] = cooldownSeconds;
                bool focused = target == FocusTarget;
                target.TakeDamage(DroneDamageCalculator.EffectiveDamage(tower.Data.AttackDamage, target.Data.DamageResistance, focused));
                if (target.IsAlive) continue;

                DroneKind killedKind = target.Data.Kind;
                Vector2 killedPos = target.Position;
                if (killedKind == DroneKind.Skrebni)
                    _scars.Add(new ScarZone { Position = killedPos, Remaining = 20f, Radius = 3f });
                _waves.Kill(target, _wallet);
                if (killedKind == DroneKind.Kamikaze && target.Data.BuildingDamage > 0f)
                    _construction.DamageBuilding(tower, target.Data.BuildingDamage);
            }
        }
    }
}
