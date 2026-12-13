using System.Collections.Generic;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Construction;

namespace AmbivalentSolipsism.Strategy.Economy
{
    // Слой 2: производственные цепочки по RecipeDataSO.
    // Здание с назначенным рецептом обрабатывается здесь, а не в EconomyService:
    // входы списываются только целиком, выходы умножаются на множитель указов.
    public sealed class RecipeService
    {
        private readonly ResourceWallet _wallet;
        private readonly ConstructionService _construction;
        private readonly IDecreeService _decrees;
        private readonly Dictionary<BuildingInstance, float> _timers = new Dictionary<BuildingInstance, float>();

        // Множитель слоя REFORMS; выставляет StrategyBootstrap по IReformService.
        public float ReformMultiplier = 1f;

        public RecipeService(ResourceWallet wallet, ConstructionService construction, IDecreeService decrees)
        {
            _wallet = wallet;
            _construction = construction;
            _decrees = decrees;
        }

        public static bool CanProcess(ResourceWallet wallet, RecipeDataSO recipe)
        {
            return wallet != null && recipe != null && wallet.CanAfford(recipe.Inputs);
        }

        public void Tick(float deltaTime)
        {
            IReadOnlyList<BuildingInstance> buildings = _construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance building = buildings[i];
                if (!building.IsOperational || building.Data == null || building.Data.Recipe == null) continue;
                RecipeDataSO recipe = building.Data.Recipe;

                _timers.TryGetValue(building, out float timer);
                timer += deltaTime;
                float duration = recipe.DurationSeconds > 0f ? recipe.DurationSeconds : 1f;
                if (timer < duration) { _timers[building] = timer; continue; }
                _timers[building] = 0f;

                if (!CanProcess(_wallet, recipe)) continue;
                _wallet.Spend(recipe.Inputs);

                float multiplier = (_decrees != null ? _decrees.ProductionMultiplier : 1f) * ReformMultiplier;
                if (multiplier == 1f) { _wallet.Add(recipe.Outputs); continue; }
                foreach (KeyValuePair<string, float> produced in ResourceAmountUtility.ToDictionary(recipe.Outputs))
                    _wallet.Add(produced.Key, produced.Value * multiplier);
            }
        }
    }
}
