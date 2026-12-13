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
    public static class AirNetworkCalculator
    {
        // Связные компоненты ПВО: башни в радиусе linkRange образуют сеть,
        // сеть действует только при размере >= 2.
        public static int CountNetworkedTowers(IReadOnlyList<Vector2> positions, float linkRange)
        {
            if (positions == null || positions.Count < 2 || linkRange <= 0f) return 0;
            bool[] visited = new bool[positions.Count];
            int networked = 0;
            for (int i = 0; i < positions.Count; i++)
            {
                if (visited[i]) continue;
                List<int> stack = new List<int> { i };
                List<int> component = new List<int>();
                visited[i] = true;
                while (stack.Count > 0)
                {
                    int current = stack[stack.Count - 1];
                    stack.RemoveAt(stack.Count - 1);
                    component.Add(current);
                    for (int j = 0; j < positions.Count; j++)
                    {
                        if (visited[j]) continue;
                        if (Vector2.Distance(positions[current], positions[j]) <= linkRange)
                        { visited[j] = true; stack.Add(j); }
                    }
                }
                if (component.Count >= 2) networked += component.Count;
            }
            return networked;
        }
    }

    // ПВО-сеть: связанные башни создают «Зону Отчуждения» — дроны в радиусе
    // сети замедляются и получают урон, сеть потребляет энергию по тикам.
    public sealed class AirDefenseNetworkService
    {
        private readonly ConstructionService _construction;
        private readonly WaveService _waves;
        private readonly ResourceWallet _wallet;
        private readonly EconomySettingsSO _settings;

        public bool ZoneActive { get; private set; }
        public int NetworkedTowers { get; private set; }

        public AirDefenseNetworkService(ConstructionService construction, WaveService waves, ResourceWallet wallet, EconomySettingsSO settings)
        {
            _construction = construction; _waves = waves; _wallet = wallet; _settings = settings;
        }

        private List<Vector2> TowerPositions()
        {
            List<Vector2> positions = new List<Vector2>();
            IReadOnlyList<BuildingInstance> buildings = _construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance b = buildings[i];
                if (!b.IsOperational || b.Data == null || !b.Data.IsAirDefense) continue;
                Vector3 world = _construction.Grid.CellToWorld(b.GridPosition);
                positions.Add(new Vector2(world.x, world.y));
            }
            return positions;
        }

        public void TickZone(float deltaTime)
        {
            ZoneActive = false;
            NetworkedTowers = 0;
            if (_settings == null) return;
            List<Vector2> towers = TowerPositions();
            NetworkedTowers = AirNetworkCalculator.CountNetworkedTowers(towers, _settings.AirNetworkLinkRange);
            if (NetworkedTowers < 2) return;

            ZoneActive = true;
            IReadOnlyList<DroneInstance> drones = _waves.ActiveDrones;
            for (int i = drones.Count - 1; i >= 0; i--)
            {
                DroneInstance drone = drones[i];
                bool inZone = false;
                for (int t = 0; t < towers.Count; t++)
                    if (Vector2.Distance(drone.Position, towers[t]) <= _settings.AirNetworkLinkRange) { inZone = true; break; }
                if (!inZone) continue;
                drone.SpeedMultiplier = _settings.ExclusionSlowFactor;
                drone.TakeDamage(_settings.ExclusionDamagePerSecond * deltaTime);
                if (!drone.IsAlive) _waves.Kill(drone, _wallet);
            }
        }

        // Вызывается по экономическому тику из Bootstrap.
        public void TickEnergy()
        {
            if (!ZoneActive || _settings == null) return;
            float cost = _settings.ExclusionEnergyPerTowerPerTick * NetworkedTowers;
            if (!_wallet.Spend(ResourceIds.Energy, cost)) ZoneActive = false;
        }
    }

    public static class RiotCalculator
    {
        public static bool ShouldRiot(float panic, EconomySettingsSO settings)
        {
            return settings != null && panic >= settings.RiotPanicThreshold;
        }
    }

    // Паника выше порога -> бунт: случайное здание получает урон и отключается.
    public sealed class RiotService
    {
        private readonly ConstructionService _construction;
        private readonly IEventBus _bus;
        private readonly EconomySettingsSO _settings;
        private readonly System.Random _random = new System.Random(12345);
        private float _timer;

        public bool RiotActive { get; private set; }

        public RiotService(ConstructionService construction, IEventBus bus, EconomySettingsSO settings)
        {
            _construction = construction; _bus = bus; _settings = settings;
        }

        public void Tick(float deltaTime, float panic)
        {
            RiotActive = RiotCalculator.ShouldRiot(panic, _settings);
            if (!RiotActive || _settings == null) { _timer = 0f; return; }
            _timer += deltaTime;
            if (_timer < _settings.RiotIntervalSeconds) return;
            _timer = 0f;

            List<BuildingInstance> candidates = new List<BuildingInstance>();
            IReadOnlyList<BuildingInstance> buildings = _construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].IsOperational && buildings[i].Data != null && !buildings[i].Data.IsHeadquarters)
                    candidates.Add(buildings[i]);
            if (candidates.Count == 0) return;

            BuildingInstance victim = candidates[_random.Next(candidates.Count)];
            victim.DisabledTimer = _settings.RiotDisableSeconds;
            _bus?.Publish(new RiotStartedEvent(victim.Data.Id));
            _bus?.Publish(new BuildingDisabledEvent(victim.Data.Id, _settings.RiotDisableSeconds));
            _construction.DamageBuilding(victim, _settings.RiotBuildingDamage);
        }
    }
}
