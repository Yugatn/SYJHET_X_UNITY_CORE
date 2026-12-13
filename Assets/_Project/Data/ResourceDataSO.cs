using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [Serializable]
    public struct ResourceAmount
    {
        public ResourceDataSO Resource;
        public float Amount;
    }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Ресурс", fileName = "Resource_")]
    public sealed class ResourceDataSO : ScriptableObject
    {
        public string Id = "metal";
        public string DisplayName = "Металл";
        [TextArea] public string Description;
        public Color Color = Color.gray;
        public float StartingAmount;
        public float StorageCap;
    }

    public static class ResourceAmountUtility
    {
        public static Dictionary<string, float> ToDictionary(IEnumerable<ResourceAmount> amounts)
        {
            Dictionary<string, float> result = new Dictionary<string, float>();
            if (amounts == null) return result;
            foreach (ResourceAmount amount in amounts)
            {
                if (amount.Resource == null) continue;
                result.TryGetValue(amount.Resource.Id, out float existing);
                result[amount.Resource.Id] = existing + amount.Amount;
            }
            return result;
        }
    }
}
