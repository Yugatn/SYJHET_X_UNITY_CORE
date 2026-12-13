using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    public enum SpeechVector { Hope, Anger, Order, Survival }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Речь", fileName = "Speech_")]
    public sealed class SpeechDataSO : ScriptableObject
    {
        public string Id = "hope";
        public string DisplayName = "Надежда";
        public SpeechVector Vector = SpeechVector.Hope;
        public float WordGain = 15f;
        public float LoyaltyDelta = 5f;
        public float PanicDelta = -10f;
        public float CooldownSeconds = 30f;
        public float BurnoutGain = 15f;
        // Реформы, противоречия которых эта речь объясняет напрямую (в обход вектора).
        public List<ReformDataSO> ExplainsReforms = new List<ReformDataSO>();
        // Амбивалентное обращение: удерживает два вектора сразу, объясняет до двух пар,
        // ценой повышенного выгорания (BurnoutGain выше обычных речей).
        public bool IsAmbivalent;
        public SpeechVector SecondaryVector = SpeechVector.Order;
    }
}
