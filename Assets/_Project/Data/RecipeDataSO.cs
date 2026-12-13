using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Рецепт производства", fileName = "Recipe_")]
    public sealed class RecipeDataSO : ScriptableObject
    {
        public string Id = "parts";
        public string DisplayName = "Детали";
        public List<ResourceAmount> Inputs = new List<ResourceAmount>();
        public List<ResourceAmount> Outputs = new List<ResourceAmount>();
        public float DurationSeconds = 10f;
    }
}
