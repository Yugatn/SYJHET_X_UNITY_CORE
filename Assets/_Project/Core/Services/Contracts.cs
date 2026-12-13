namespace AmbivalentSolipsism.Core.Services
{
    public interface IEconomyService
    {
        float Get(string resourceId);
        bool CanAfford(string resourceId, float amount);
        void Add(string resourceId, float amount);
        bool Spend(string resourceId, float amount);
    }

    public interface IConstructionService
    {
        bool TryPlace(string buildingId, int gridX, int gridY);
        int ConstructedCount { get; }
    }

    public interface IDecreeService
    {
        bool ActivateDecree(string decreeId);
        string ActiveDecreeId { get; }
        float ProductionMultiplier { get; }
    }

    public interface ISpeechService
    {
        bool PerformSpeech(string speechId);
        float Burnout { get; }
    }

    public interface IGameModeService
    {
        GameMode CurrentMode { get; }
        void SwitchTo(GameMode mode);
    }

    public interface IPanicService
    {
        float Panic { get; }
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    public interface IPlacementSelectionService
    {
        string SelectedBuildingId { get; set; }
    }

    public interface ISaveGameService
    {
        void SaveGame();
        void LoadGame();
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    public interface ITaxService
    {
        float TaxRate { get; }
        void SetTaxRate(float rate);
        void AdjustTax(float delta);
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    // Слой REFORMS общается со STRATEGY/META только через этот контракт.
    // Вектор речи передаётся строкой ("Hope"/"Anger"/"Order"/"Survival"),
    // чтобы CORE не зависел от DATA (SpeechVector живёт в DATA).
    public interface IReformService
    {
        bool EnactReform(string reformId);
        bool IsActive(string reformId);
        bool IsEnacting(string reformId);
        float ProductionMultiplier { get; }
        int UnexplainedContradictions { get; }
        bool TryExplainSpeech(string speechVector);
        bool TryExplainSpeechFor(string speechVector, System.Collections.Generic.IEnumerable<string> reformIds);
        System.Collections.Generic.IReadOnlyList<string> ActiveReformIds { get; }
        void Tick(float deltaTime);
        void RestoreActive(System.Collections.Generic.IEnumerable<string> reformIds);
    }

    public interface ICognitiveDissonanceService
    {
        float Dissonance { get; }
        void Add(float delta);
        void Restore(float value);
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    public interface IFactionService
    {
        float GetInfluence(string factionId);
        System.Collections.Generic.List<AmbivalentSolipsism.Core.Save.FactionEntry> CaptureEntries();
        void Restore(System.Collections.Generic.IEnumerable<AmbivalentSolipsism.Core.Save.FactionEntry> entries);
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    // Слой STEALTH публикует состояние уровня только через этот контракт,
    // чтобы UI/META не ссылались на STEALTH напрямую.
    public interface IStealthService
    {
        int ZoneIndex { get; }
        int Reputation { get; }
        float MaxDetection { get; }
        bool MissionCompleted { get; }
        bool LastSuccess { get; }
        void AttemptFlee();
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    // Кодекс Амбивалентности: UI читает только открытые тезисы,
    // META-сервис открывает их по событиям шины.
    public interface ICodexService
    {
        bool IsUnlocked(string entryId);
        System.Collections.Generic.IReadOnlyList<string> UnlockedIds { get; }
        void Restore(System.Collections.Generic.IEnumerable<string> unlockedIds);
    }
}

namespace AmbivalentSolipsism.Core.Services
{
    // Финальный выбор Акта III: UI спрашивает доступность и делает выбор,
    // последствия применяет META через экономику и диссонанс.
    public interface IFinaleService
    {
        bool Available { get; }
        string ChosenId { get; }
        bool CanChoose(string choiceId);
        bool Choose(string choiceId);
        void Restore(string chosenId);
    }
}
