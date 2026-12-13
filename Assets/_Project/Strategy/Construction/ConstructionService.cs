using System.Collections.Generic;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Economy;
using UnityEngine;

namespace AmbivalentSolipsism.Strategy.Construction
{
    public sealed class ConstructionService : IConstructionService
    {
        private readonly ResourceWallet _wallet;
        private readonly GridMap _grid;
        private readonly GameDataCatalogSO _catalog;
        private readonly IEventBus _bus;
        private readonly List<BuildingInstance> _buildings = new List<BuildingInstance>();

        public IReadOnlyList<BuildingInstance> Buildings { get { return _buildings; } }
        public GridMap Grid { get { return _grid; } }
        public int ConstructedCount
        {
            get { int n = 0; for (int i = 0; i < _buildings.Count; i++) if (_buildings[i].IsConstructed) n++; return n; }
        }

        public ConstructionService(ResourceWallet wallet, GridMap grid, GameDataCatalogSO catalog, IEventBus bus)
        {
            _wallet = wallet; _grid = grid; _catalog = catalog; _bus = bus;
        }

        public bool TryPlace(string buildingId, int gridX, int gridY)
        {
            BuildingDataSO data = _catalog != null ? _catalog.FindBuilding(buildingId) : null;
            return TryPlace(data, new Vector2Int(gridX, gridY), true);
        }

        public bool TryPlace(BuildingDataSO data, Vector2Int cell, bool chargeCost)
        {
            if (data == null) return false;
            if (!_grid.IsFree(cell, data.GridSize)) return false;
            if (chargeCost && !_wallet.Spend(data.Costs)) return false;
            BuildingInstance instance = new BuildingInstance(data, cell);
            _buildings.Add(instance);
            _grid.Occupy(cell, data.GridSize);
            _bus?.Publish(new BuildingPlacedEvent(data.Id, cell.x, cell.y));
            if (instance.IsConstructed) _bus?.Publish(new BuildingConstructedEvent(data.Id));
            return true;
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < _buildings.Count; i++)
            {
                BuildingInstance building = _buildings[i];
                if (building.DisabledTimer > 0f) building.DisabledTimer -= deltaTime;
                if (building.IsConstructed) continue;
                building.BuildRemaining -= deltaTime;
                if (building.IsConstructed) _bus?.Publish(new BuildingConstructedEvent(building.Data.Id));
            }
        }

        public void DamageBuilding(BuildingInstance building, float damage)
        {
            if (building == null || damage <= 0f) return;
            building.Health -= damage;
            if (building.Health > 0f) return;
            _grid.Free(building.GridPosition, building.Data.GridSize);
            _buildings.Remove(building);
            _bus?.Publish(new BuildingDestroyedEvent(building.Data.Id));
        }

        public void Restore(BuildingDataSO data, Vector2Int cell, float health, bool constructed)
        {
            if (data == null || !_grid.IsFree(cell, data.GridSize)) return;
            BuildingInstance instance = new BuildingInstance(data, cell) { Health = health };
            if (constructed) instance.BuildRemaining = 0f;
            _buildings.Add(instance);
            _grid.Occupy(cell, data.GridSize);
        }

        public void Clear()
        {
            for (int i = 0; i < _buildings.Count; i++)
                _grid.Free(_buildings[i].GridPosition, _buildings[i].Data.GridSize);
            _buildings.Clear();
        }
    }
}
