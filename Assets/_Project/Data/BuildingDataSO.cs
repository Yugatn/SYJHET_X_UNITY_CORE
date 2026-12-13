using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Здание", fileName = "Building_")]
    public sealed class BuildingDataSO : ScriptableObject
    {
        public string Id = "gathering_center";
        public string DisplayName = "Центр Сбора";
        [TextArea] public string Description;
        public Vector2Int GridSize = Vector2Int.one;
        public float BuildSeconds = 5f;
        public float MaxHealth = 100f;
        public bool IsHeadquarters;
        public bool IsUnderground;
        public List<ResourceAmount> Costs = new List<ResourceAmount>();
        public RecipeDataSO Recipe;
        public List<ResourceAmount> Production = new List<ResourceAmount>();
        public List<ResourceAmount> Consumption = new List<ResourceAmount>();
        public float ProductionIntervalSeconds = 5f;
        public bool IsAirDefense;
        public float AttackRange = 6f;
        public float AttackDamage = 25f;
        public float AttackIntervalSeconds = 1f;
        public Color Color = Color.white;
    }
}
