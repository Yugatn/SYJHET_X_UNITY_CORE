using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    [Serializable]
    public sealed class WaveEntry
    {
        public DroneDataSO Drone;
        public int Count = 3;
        public float SpawnIntervalSeconds = 2f;
    }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Волна дронов", fileName = "Wave_")]
    public sealed class WaveDataSO : ScriptableObject
    {
        public int WaveNumber = 1;
        public float DelayBeforeWaveSeconds = 10f;
        public List<WaveEntry> Entries = new List<WaveEntry>();
    }
}
