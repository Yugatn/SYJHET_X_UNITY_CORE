using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Фракция", fileName = "Faction_")]
    public sealed class FactionDataSO : ScriptableObject
    {
        public string Id = "loyalists";
        public string DisplayName = "Лоялисты";
        [Range(0f, 100f)] public float StartingInfluence = 50f;
    }
}
