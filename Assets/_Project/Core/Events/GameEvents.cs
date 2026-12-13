namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct ResourceChangedEvent
    {
        public readonly string ResourceId;
        public readonly float NewAmount;
        public readonly float Delta;
        public ResourceChangedEvent(string resourceId, float newAmount, float delta)
        { ResourceId = resourceId; NewAmount = newAmount; Delta = delta; }
    }

    public readonly struct BuildingPlacedEvent
    {
        public readonly string BuildingId;
        public readonly int GridX;
        public readonly int GridY;
        public BuildingPlacedEvent(string buildingId, int gridX, int gridY)
        { BuildingId = buildingId; GridX = gridX; GridY = gridY; }
    }

    public readonly struct BuildingConstructedEvent
    {
        public readonly string BuildingId;
        public BuildingConstructedEvent(string buildingId) { BuildingId = buildingId; }
    }

    public readonly struct WaveStartedEvent
    {
        public readonly int WaveNumber;
        public WaveStartedEvent(int waveNumber) { WaveNumber = waveNumber; }
    }

    public readonly struct WaveClearedEvent
    {
        public readonly int WaveNumber;
        public WaveClearedEvent(int waveNumber) { WaveNumber = waveNumber; }
    }

    public readonly struct DroneDestroyedEvent
    {
        public readonly string DroneId;
        public DroneDestroyedEvent(string droneId) { DroneId = droneId; }
    }

    public readonly struct DroneReachedHQEvent
    {
        public readonly string DroneId;
        public readonly float Damage;
        public DroneReachedHQEvent(string droneId, float damage) { DroneId = droneId; Damage = damage; }
    }

    public readonly struct HQHealthChangedEvent
    {
        public readonly float Current;
        public readonly float Max;
        public HQHealthChangedEvent(float current, float max) { Current = current; Max = max; }
    }

    public readonly struct HQDestroyedEvent { }

    public readonly struct DecreeActivatedEvent
    {
        public readonly string DecreeId;
        public DecreeActivatedEvent(string decreeId) { DecreeId = decreeId; }
    }

    public readonly struct SpeechPerformedEvent
    {
        public readonly string SpeechId;
        public readonly float WordGained;
        public SpeechPerformedEvent(string speechId, float wordGained)
        { SpeechId = speechId; WordGained = wordGained; }
    }

    public readonly struct PanicChangedEvent
    {
        public readonly float Panic;
        public PanicChangedEvent(float panic) { Panic = panic; }
    }

    public readonly struct GameModeChangedEvent
    {
        public readonly GameMode Mode;
        public GameModeChangedEvent(GameMode mode) { Mode = mode; }
    }

    public readonly struct CrisisStartedEvent
    {
        public readonly string CrisisId;
        public CrisisStartedEvent(string crisisId) { CrisisId = crisisId; }
    }

    public readonly struct StealthCompletedEvent
    {
        public readonly string MissionId;
        public readonly bool Success;
        public readonly int Reputation;
        public StealthCompletedEvent(string missionId, bool success, int reputation)
        { MissionId = missionId; Success = success; Reputation = reputation; }
    }

    public readonly struct ConsolidationStartedEvent
    {
        public readonly string CrisisId;
        public ConsolidationStartedEvent(string crisisId) { CrisisId = crisisId; }
    }

    public readonly struct StealthDetectedEvent
    {
        public readonly string EnemyId;
        public StealthDetectedEvent(string enemyId) { EnemyId = enemyId; }
    }

    public readonly struct NoiseEvent
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Radius;
        public NoiseEvent(float x, float y, float radius) { X = x; Y = y; Radius = radius; }
    }

    public readonly struct ReputationChangedEvent
    {
        public readonly int Reputation;
        public readonly int Delta;
        public ReputationChangedEvent(int reputation, int delta) { Reputation = reputation; Delta = delta; }
    }

    public readonly struct FightStartedEvent
    {
        public readonly string EnemyId;
        public FightStartedEvent(string enemyId) { EnemyId = enemyId; }
    }

    public readonly struct FleeAttemptedEvent { }

    public readonly struct GameSavedEvent
    {
        public readonly string Slot;
        public GameSavedEvent(string slot) { Slot = slot; }
    }

    public readonly struct GameLoadedEvent
    {
        public readonly string Slot;
        public GameLoadedEvent(string slot) { Slot = slot; }
    }
}

namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct RiotStartedEvent
    {
        public readonly string BuildingId;
        public RiotStartedEvent(string buildingId) { BuildingId = buildingId; }
    }

    public readonly struct BuildingDisabledEvent
    {
        public readonly string BuildingId;
        public readonly float Seconds;
        public BuildingDisabledEvent(string buildingId, float seconds) { BuildingId = buildingId; Seconds = seconds; }
    }

    public readonly struct BuildingDestroyedEvent
    {
        public readonly string BuildingId;
        public BuildingDestroyedEvent(string buildingId) { BuildingId = buildingId; }
    }

    public readonly struct DroneFocusedEvent
    {
        public readonly string DroneId;
        public DroneFocusedEvent(string droneId) { DroneId = droneId; }
    }
}

namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct ReformEnactedEvent
    {
        public readonly string ReformId;
        public ReformEnactedEvent(string reformId) { ReformId = reformId; }
    }

    public readonly struct ReformExplainedEvent
    {
        public readonly string ReformId;
        public readonly string SpeechVector;
        public ReformExplainedEvent(string reformId, string speechVector)
        { ReformId = reformId; SpeechVector = speechVector; }
    }

    public readonly struct CognitiveDissonanceChangedEvent
    {
        public readonly float Dissonance;
        public readonly float Delta;
        public CognitiveDissonanceChangedEvent(float dissonance, float delta)
        { Dissonance = dissonance; Delta = delta; }
    }
}

namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct FactionInfluenceChangedEvent
    {
        public readonly string FactionId;
        public readonly float Influence;
        public readonly float Delta;
        public FactionInfluenceChangedEvent(string factionId, float influence, float delta)
        { FactionId = factionId; Influence = influence; Delta = delta; }
    }
}

namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct CodexUnlockedEvent
    {
        public readonly string EntryId;
        public CodexUnlockedEvent(string entryId) { EntryId = entryId; }
    }
}

namespace AmbivalentSolipsism.Core.Events
{
    public readonly struct FinaleChosenEvent
    {
        public readonly string ChoiceId;
        public FinaleChosenEvent(string choiceId) { ChoiceId = choiceId; }
    }
}
