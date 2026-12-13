using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    public enum ReformBranch { Economic, Political, Ideological, Military, Anomalous }

    // Философская линия реформы: какую «истину» она утверждает.
    public enum PhilosophyLine { Order, Chaos, Hope, Survival, Ambivalence, Rational }

    [Serializable]
    public sealed class ReformFactionShift
    {
        public string FactionId;
        public float Delta;
    }

    // Реформа как нарратив: противоречие — норма, наказывается только
    // необъяснённое противоречие (см. Docs/PHILOSOPHY.md, тезисы 2-3).
    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Реформа", fileName = "Reform_")]
    public sealed class ReformDataSO : ScriptableObject
    {
        public string Id = "reform_id";
        public string DisplayName = "Реформа";
        public ReformBranch Branch = ReformBranch.Political;
        public PhilosophyLine Philosophy = PhilosophyLine.Ambivalence;
        [TextArea] public string Description;
        // Философская вставка: цитата Югатна при противоречии и строка в Кодексе.
        [TextArea] public string PhilosophyNote;
        public float CostWord = 10f;
        public float CostMetal;
        public float EnactmentSeconds = 20f;
        public float ProductionMultiplier = 1f;
        public float PanicDelta;
        public float DissonanceOnContradiction = 30f;
        // Сколько диссонанса снимает объяснение именно этой реформы; 0 = глобальное значение ReformSettingsSO.
        public float Explainability;
        public float DissonanceDecayBonusPerMinute;
        public List<ReformDataSO> Requires = new List<ReformDataSO>();
        public List<ReformDataSO> Contradicts = new List<ReformDataSO>();
        public SpeechVector ExplanationVector = SpeechVector.Hope;
        [TextArea] public List<string> ExplanationLines = new List<string>();
        public List<ReformFactionShift> FactionShifts = new List<ReformFactionShift>();
    }
}
