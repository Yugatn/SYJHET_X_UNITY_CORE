using System.Collections.Generic;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Construction;

namespace AmbivalentSolipsism.Strategy.Economy
{
    public sealed class EconomyService
    {
        private readonly ResourceWallet _wallet;
        private readonly ConstructionService _construction;
        private readonly IDecreeService _decrees;
        private readonly Dictionary<BuildingInstance, float> _timers = new Dictionary<BuildingInstance, float>();

        // Множитель слоя REFORMS; выставляет StrategyBootstrap по IReformService.
        public float ReformMultiplier = 1f;

        public EconomyService(ResourceWallet wallet, ConstructionService construction, IDecreeService decrees)
        {
            _wallet = wallet;
            _construction = construction;
            _decrees = decrees;
        }

        public void Tick(float deltaTime)
        {
            IReadOnlyList<BuildingInstance> buildings = _construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance building = buildings[i];
                if (!building.IsOperational || building.Data == null || building.Data.Recipe != null) continue;
                if (building.Data.Production.Count == 0 && building.Data.Consumption.Count == 0) continue;

                _timers.TryGetValue(building, out float timer);
                timer += deltaTime;
                float interval = building.Data.ProductionIntervalSeconds > 0f ? building.Data.ProductionIntervalSeconds : 1f;
                if (timer < interval) { _timers[building] = timer; continue; }
                _timers[building] = 0f;

                if (!_wallet.CanAfford(building.Data.Consumption)) continue;
                _wallet.Spend(building.Data.Consumption);

                float multiplier = (_decrees != null ? _decrees.ProductionMultiplier : 1f) * ReformMultiplier;
                if (multiplier == 1f) { _wallet.Add(building.Data.Production); continue; }
                foreach (KeyValuePair<string, float> produced in ResourceAmountUtility.ToDictionary(building.Data.Production))
                    _wallet.Add(produced.Key, produced.Value * multiplier);
            }
        }
    }
}
