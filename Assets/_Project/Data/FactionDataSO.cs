using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Фракция", fileName = "Faction_")]
    public sealed class FactionDataSO : ScriptableObject
    {
        public string Id = "loyalists";
        public string DisplayName = "Лоялисты";
        [Range(0f, 100f)] public float StartingInfluence = 50f;
        // Философская «платформа»: какую истину фракция требует от мира.
        [TextArea] public string Platform;
        public PhilosophyLine Philosophy = PhilosophyLine.Ambivalence;
    }
}
