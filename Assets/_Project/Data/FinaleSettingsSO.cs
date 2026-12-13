using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    // Один финальный выбор Акта III: философская позиция, цена и послесловие.
    // Требования и эффекты — данные: баланс финала правится без кода.
    [Serializable]
    public sealed class FinalChoiceData
    {
        public string Id = "symbiosis";
        public string Title = "Симбиоз";
        public PhilosophyLine Philosophy = PhilosophyLine.Ambivalence;
        [TextArea] public string Description;
        [TextArea] public string Epilogue;
        public float MinWord;
        public float MinEcho;
        public int MinCodexTheses;
        public float DissonanceDelta;
        public float WordDelta;
        public float EchoDelta;
    }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Настройки финала", fileName = "FinaleSettings")]
    public sealed class FinaleSettingsSO : ScriptableObject
    {
        // Финал открывается, когда игрок хоть раз удержал противоречие:
        // шкала диссонанса однажды достигла этого порога.
        public float DissonanceThreshold = 30f;
        [TextArea] public string CreditsText;
        public List<FinalChoiceData> Choices = new List<FinalChoiceData>();

        public FinalChoiceData FindChoice(string id)
        {
            return Choices.Find(c => c != null && c.Id == id);
        }
    }
}
