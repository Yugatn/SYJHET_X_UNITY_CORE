using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Save;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Construction;
using AmbivalentSolipsism.Strategy.Decrees;
using AmbivalentSolipsism.Strategy.Defense;
using AmbivalentSolipsism.Strategy.Economy;
using AmbivalentSolipsism.Strategy.Social;
using AmbivalentSolipsism.Strategy.Speeches;
using AmbivalentSolipsism.Strategy.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AmbivalentSolipsism.Strategy
{
    // Точка входа Слоя 1 (MVP). Собирает сервисы стратегии, регистрирует их
    // в ServiceLocator и тикает системы из настроек ScriptableObject.
    public sealed class StrategyBootstrap : MonoBehaviour, IPlacementSelectionService, ISaveGameService
    {
        [Header("Данные (ScriptableObject)")]
        [SerializeField] private GameDataCatalogSO _catalog;
        [SerializeField] private Camera _camera;
        [SerializeField] private Vector2 _droneSpawnPoint = new Vector2(-9f, 6f);
        [SerializeField] private string _saveSlot = "slot1";

        public GameDataCatalogSO Catalog { get { return _catalog; } }
        public ResourceWallet Wallet { get; private set; }
        public ConstructionService Construction { get; private set; }
        public WaveService Waves { get; private set; }
        public Headquarters HQ { get; private set; }
        public string SelectedBuildingId { get; set; }
        public bool Won { get; private set; }
        public bool Lost { get; private set; }

        private IEventBus _bus;
        private EconomyService _economy;
        private DefenseService _defense;
        private AirDefenseNetworkService _network;
        private RiotService _riot;
        private DecreeService _decrees;
        private RecipeService _recipes;
        private TaxService _taxes;
        private SocialReformService _social;
        private SpeechService _speeches;
        private PanicService _panic;
        private IReformService _reforms;
        private ICognitiveDissonanceService _dissonance;
        private ISaveService _save;
        private float _tickTimer;
        private float _panicTimer;
        private readonly Dictionary<BuildingInstance, GameObject> _buildingViews = new Dictionary<BuildingInstance, GameObject>();
        private readonly Dictionary<DroneInstance, GameObject> _droneViews = new Dictionary<DroneInstance, GameObject>();

        private void Awake()
        {
            // Шина событий переживает смену сцен (ServiceLocator статический):
            // при возврате из стелса CrisisLoopController и сервисы должны
            // продолжать получать события, поэтому IEventBus переиспользуется.
            if (!ServiceLocator.TryGet<IEventBus>(out _bus) || _bus == null)
            {
                _bus = new EventBus();
                ServiceLocator.Register<IEventBus>(_bus);
            }
            _save = new SaveService(_bus);
            ServiceLocator.Register<ISaveService>(_save);
            ServiceLocator.Register<IPlacementSelectionService>(this);
            ServiceLocator.Register<ISaveGameService>(this);

            if (_catalog == null)
            {
                Debug.LogError("StrategyBootstrap: не назначен GameDataCatalogSO. Запустите меню «Эхо → Слой 1 → Создать данные по умолчанию» и назначьте каталог.");
                enabled = false;
                return;
            }
            if (_camera == null) _camera = Camera.main;

            EconomySettingsSO settings = _catalog.EconomySettings;
            int gridW = settings != null ? settings.GridWidth : 16;
            int gridH = settings != null ? settings.GridHeight : 12;

            Wallet = new ResourceWallet(_bus, _catalog.Resources);
            ServiceLocator.Register<IEconomyService>(Wallet);
            ServiceLocator.Register<GameDataCatalogSO>(_catalog);

            GridMap grid = new GridMap(gridW, gridH);
            Construction = new ConstructionService(Wallet, grid, _catalog, _bus);
            ServiceLocator.Register<IConstructionService>(Construction);

            _panic = new PanicService(_bus, Wallet, settings);
            ServiceLocator.Register<IPanicService>(_panic);

            _decrees = new DecreeService(Wallet, _catalog, _bus, _panic);
            ServiceLocator.Register<IDecreeService>(_decrees);

            _recipes = new RecipeService(Wallet, Construction, _decrees);
            _taxes = new TaxService(Wallet, _panic, settings);
            ServiceLocator.Register<ITaxService>(_taxes);
            _social = new SocialReformService(_bus, _decrees, _panic);

            _speeches = new SpeechService(Wallet, _catalog, _bus, _panic, settings);
            ServiceLocator.Register<ISpeechService>(_speeches);

            _economy = new EconomyService(Wallet, Construction, _decrees);
            _riot = new RiotService(Construction, _bus, settings);
            Waves = new WaveService(_bus);
            _defense = new DefenseService(Construction, Waves, Wallet);
            _network = new AirDefenseNetworkService(Construction, Waves, Wallet, settings);

            BuildingDataSO hqData = _catalog.Buildings.Find(b => b != null && b.IsHeadquarters);
            HQ = new Headquarters(_bus, hqData != null ? hqData.MaxHealth : 100f);
            if (hqData != null)
                Construction.TryPlace(hqData, new Vector2Int(gridW / 2, gridH / 2), false);

            _bus.Subscribe<WaveClearedEvent>(OnWaveCleared);
            _bus.Subscribe<HQDestroyedEvent>(OnHQDestroyed);
            _bus.Subscribe<BuildingPlacedEvent>(OnBuildingPlaced);
            _bus.Subscribe<ReformEnactedEvent>(OnReformEnacted);
            _bus.Subscribe<BuildingDestroyedEvent>(e => RefreshBuildingViews());

            if (_catalog.Waves.Count > 0) Waves.StartWave(_catalog.Waves[0]);
            RefreshBuildingViews();
        }

        private void Update()
        {
            if (Won || Lost || _catalog == null) { SyncDroneViews(); return; }
            float dt = Time.deltaTime;
            EconomySettingsSO settings = _catalog.EconomySettings;
            float tick = settings != null ? settings.TickIntervalSeconds : 1f;

            EnsureReformServices();
            if (_reforms != null)
            {
                _reforms.Tick(dt);
                _economy.ReformMultiplier = _reforms.ProductionMultiplier;
                _recipes.ReformMultiplier = _reforms.ProductionMultiplier;
            }
            HQ.TickBurn(dt);
            _riot.Tick(dt, _panic.Panic);
            Construction.Tick(dt);
            _decrees.Tick(dt);
            _speeches.Tick(dt);
            _recipes.Tick(dt);
            _social.Tick(dt);

            _tickTimer += dt;
            if (_tickTimer >= tick) { _tickTimer = 0f; _economy.Tick(tick); _taxes.Tick(); _network.TickEnergy(); }

            _panicTimer += dt;
            if (_panicTimer >= tick)
            {
                _panicTimer = 0f;
                float fraction = HQ.MaxHealth > 0f ? HQ.Health / HQ.MaxHealth : 0f;
                _panic.Tick(fraction);
                if (_dissonance != null && _catalog.ReformSettings != null)
                    _panic.Add(AmbivalentSolipsism.Core.DissonanceMath.PanicPerTick(_dissonance.Dissonance,
                        _catalog.ReformSettings.DissonancePanicThreshold, _catalog.ReformSettings.DissonancePanicPerTick));
            }

            _network.TickZone(dt);
            Vector3 hqWorld = HQWorldPosition();
            Waves.Tick(dt, _droneSpawnPoint, new Vector2(hqWorld.x, hqWorld.y), HQ);
            _defense.Tick(dt, Construction.Grid);

            HandlePlacementInput();
            SyncDroneViews();
        }

        private void EnsureReformServices()
        {
            if (_reforms == null) ServiceLocator.TryGet<IReformService>(out _reforms);
            if (_dissonance == null) ServiceLocator.TryGet<ICognitiveDissonanceService>(out _dissonance);
        }

        private Vector3 HQWorldPosition()
        {
            IReadOnlyList<BuildingInstance> buildings = Construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
                if (buildings[i].Data != null && buildings[i].Data.IsHeadquarters)
                    return Construction.Grid.CellToWorld(buildings[i].GridPosition);
            return Vector3.zero;
        }

        private void HandlePlacementInput()
        {
            if (_camera == null || Mouse.current == null) return;
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            Vector2 screen = Mouse.current.position.ReadValue();
            Vector3 world = _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));
            if (SelectedBuildingId == null)
            {
                IReadOnlyList<DroneInstance> drones = Waves.ActiveDrones;
                for (int i = 0; i < drones.Count; i++)
                {
                    if (Vector2.Distance(drones[i].Position, new Vector2(world.x, world.y)) <= 1f)
                    {
                        _defense.FocusTarget = drones[i];
                        _bus.Publish(new DroneFocusedEvent(drones[i].Data.Id));
                        break;
                    }
                }
                return;
            }
            GridMap grid = Construction.Grid;
            int cellX = Mathf.FloorToInt(world.x + grid.Width / 2f);
            int cellY = Mathf.FloorToInt(world.y + grid.Height / 2f);
            Construction.TryPlace(SelectedBuildingId, cellX, cellY);
            RefreshBuildingViews();
        }

        private void OnBuildingPlaced(BuildingPlacedEvent e) { RefreshBuildingViews(); }

        private void OnReformEnacted(ReformEnactedEvent e)
        {
            // Немедленный эффект реформы на панику — из данных, не из кода.
            AmbivalentSolipsism.Data.ReformDataSO reform = _catalog != null ? _catalog.FindReform(e.ReformId) : null;
            if (reform != null && reform.PanicDelta != 0f) _panic.Add(reform.PanicDelta);
        }
        private void OnWaveCleared(WaveClearedEvent e) { Won = true; }
        private void OnHQDestroyed(HQDestroyedEvent e) { Lost = true; }

        private void RefreshBuildingViews()
        {
            if (Construction == null) return;
            IReadOnlyList<BuildingInstance> buildings = Construction.Buildings;
            List<BuildingInstance> staleViews = new List<BuildingInstance>();
            foreach (KeyValuePair<BuildingInstance, GameObject> pair in _buildingViews)
            {
                bool alive = false;
                for (int i = 0; i < buildings.Count; i++) if (buildings[i] == pair.Key) { alive = true; break; }
                if (!alive) staleViews.Add(pair.Key);
            }
            for (int i = 0; i < staleViews.Count; i++) { Destroy(_buildingViews[staleViews[i]]); _buildingViews.Remove(staleViews[i]); }
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance building = buildings[i];
                if (_buildingViews.ContainsKey(building)) continue;
                Vector3 pos = Construction.Grid.CellToWorld(building.GridPosition);
                Vector2 scale = new Vector2(building.Data.GridSize.x * 0.9f, building.Data.GridSize.y * 0.9f);
                GameObject view = ProceduralView.CreateQuad("Building_" + building.Data.Id, pos, scale, building.Data.Color, transform);
                _buildingViews[building] = view;
            }
        }

        private void SyncDroneViews()
        {
            if (Waves == null) return;
            IReadOnlyList<DroneInstance> drones = Waves.ActiveDrones;
            HashSet<DroneInstance> alive = new HashSet<DroneInstance>();
            for (int i = 0; i < drones.Count; i++)
            {
                DroneInstance drone = drones[i];
                alive.Add(drone);
                if (!_droneViews.TryGetValue(drone, out GameObject view))
                {
                    view = ProceduralView.CreateQuad("Drone_" + drone.Data.Id, drone.Position, Vector2.one * 0.5f, drone.Data.Color, transform);
                    _droneViews[drone] = view;
                }
                view.transform.position = new Vector3(drone.Position.x, drone.Position.y, 0f);
            }
            List<DroneInstance> stale = new List<DroneInstance>();
            foreach (KeyValuePair<DroneInstance, GameObject> pair in _droneViews)
                if (!alive.Contains(pair.Key)) stale.Add(pair.Key);
            for (int i = 0; i < stale.Count; i++) { Destroy(_droneViews[stale[i]]); _droneViews.Remove(stale[i]); }
        }

        public void SaveGame()
        {
            SaveData data = new SaveData
            {
                Mode = GameMode.Strategy.ToString(),
                HQHealth = HQ.Health,
                Panic = _panic.Panic,
                Burnout = _speeches.Burnout,
                ActiveDecreeId = _decrees.ActiveDecreeId,
                ActiveReforms = _reforms != null ? new System.Collections.Generic.List<string>(_reforms.ActiveReformIds) : new System.Collections.Generic.List<string>(),
                Factions = ServiceLocator.TryGet<IFactionService>(out IFactionService factionService) && factionService != null ? factionService.CaptureEntries() : new System.Collections.Generic.List<FactionEntry>(),
                Dissonance = _dissonance != null ? _dissonance.Dissonance : 0f,
                CodexUnlocked = ServiceLocator.TryGet<ICodexService>(out ICodexService codexService) && codexService != null ? new System.Collections.Generic.List<string>(codexService.UnlockedIds) : new System.Collections.Generic.List<string>(),
                FinalChoiceId = ServiceLocator.TryGet<IFinaleService>(out IFinaleService finaleService) && finaleService != null ? finaleService.ChosenId : null,
                Resources = Wallet.ToSaveEntries()
            };
            IReadOnlyList<BuildingInstance> buildings = Construction.Buildings;
            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingInstance b = buildings[i];
                data.Buildings.Add(new BuildingEntry
                {
                    DataId = b.Data.Id, GridX = b.GridPosition.x, GridY = b.GridPosition.y,
                    Health = b.Health, Constructed = b.IsConstructed
                });
            }
            _save.Save(data, _saveSlot);
        }

        public void LoadGame()
        {
            SaveData data = _save.Load(_saveSlot);
            if (data == null) return;
            Construction.Clear();
            foreach (KeyValuePair<BuildingInstance, GameObject> pair in _buildingViews) Destroy(pair.Value);
            _buildingViews.Clear();
            Waves.Clear();
            Wallet.LoadEntries(data.Resources);
            for (int i = 0; i < data.Buildings.Count; i++)
            {
                BuildingEntry entry = data.Buildings[i];
                Construction.Restore(_catalog.FindBuilding(entry.DataId),
                    new UnityEngine.Vector2Int(entry.GridX, entry.GridY), entry.Health, entry.Constructed);
            }
            HQ.Restore(data.HQHealth);
            _panic.Restore(data.Panic);
            _speeches.RestoreBurnout(data.Burnout);
            _decrees.RestoreActive(data.ActiveDecreeId);
            EnsureReformServices();
            if (_reforms != null) _reforms.RestoreActive(data.ActiveReforms);
            if (_dissonance != null) _dissonance.Restore(data.Dissonance);
            if (ServiceLocator.TryGet<IFactionService>(out IFactionService factions) && factions != null) factions.Restore(data.Factions);
            if (ServiceLocator.TryGet<ICodexService>(out ICodexService codex) && codex != null) codex.Restore(data.CodexUnlocked);
            if (ServiceLocator.TryGet<IFinaleService>(out IFinaleService finale) && finale != null) finale.Restore(data.FinalChoiceId);
            Won = false; Lost = false;
            RefreshBuildingViews();
            if (_catalog.Waves.Count > 0) Waves.StartWave(_catalog.Waves[0]);
        }
    }
}
