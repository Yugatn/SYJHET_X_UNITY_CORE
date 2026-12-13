using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    public enum DroneKind { Scout, Kamikaze, Flame, Skrebni }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Дрон", fileName = "Drone_")]
    public sealed class DroneDataSO : ScriptableObject
    {
        public string Id = "scout_drone";
        public string DisplayName = "Дрон-разведчик";
        public float MaxHealth = 30f;
        public float Speed = 1.5f;
        public DroneKind Kind = DroneKind.Scout;
        public float DamageToHQ = 10f;
        public float DamageResistance;
        public float BurnDps;
        public float BurnDurationSeconds;
        public float BuildingDamage;
        public List<ResourceAmount> Reward = new List<ResourceAmount>();
        public Color Color = Color.red;
    }
}
