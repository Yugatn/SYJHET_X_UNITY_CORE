using UnityEngine;

namespace AmbivalentSolipsism.Data
{
    // Событие-источник, открывающее тезис Кодекса. Условия — данные, не код:
    // дизайнер может пересобрать прогрессию, меняя только это поле.
    public enum CodexUnlock
    {
        OnStart,
        FirstReform,
        FirstContradiction,
        FirstExplanation,
        AmbivalentSpeech,
        StealthComplete,
        HighDissonance
    }

    [CreateAssetMenu(menuName = "Амбивалентный Солипсизм/Данные/Тезис Кодекса", fileName = "Codex_")]
    public sealed class CodexEntryDataSO : ScriptableObject
    {
        public string Id = "thesis_two_truths";
        public string Title = "Две правды";
        [TextArea] public string Text;
        public CodexUnlock Unlock = CodexUnlock.OnStart;
    }
}
