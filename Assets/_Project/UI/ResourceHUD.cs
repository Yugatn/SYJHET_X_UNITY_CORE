using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmbivalentSolipsism.UI
{
    // HUD только отображает состояние сервисов и шлёт намерения через
    // интерфейсы CORE. Игровой логики здесь нет. Если поля не назначены
    // в сцене, HUD строит greybox-интерфейс в рантайме — сцена итерации
    // запускается без ручной настройки и без TMP Essentials.
    public sealed class ResourceHUD : MonoBehaviour
    {
        [SerializeField] private Text _resourcesText;
        [SerializeField] private Text _hqText;
        [SerializeField] private Text _panicText;
        [SerializeField] private Text _dissonanceText;
        [SerializeField] private Text _factionsText;
        [SerializeField] private Text _statusText;

        private IEventBus _bus;
        private float _dissonance;
        private Vector2 _statusBasePos;
        private Vector2 _dissonanceBasePos;
        private bool _basePosCaptured;
        private readonly string[] _resourceIds = { ResourceIds.Metal, ResourceIds.Food, ResourceIds.Energy, ResourceIds.Word, ResourceIds.Echo, ResourceIds.Oil, ResourceIds.Grain, ResourceIds.Flour, ResourceIds.Parts, ResourceIds.Plastic };
        private readonly string[] _resourceNames = { "Металл", "Еда", "Энергия", "Слово", "Эхо", "Нефть", "Зерно", "Мука", "Детали", "Пластик" };

        private void Start()
        {
            if (_resourcesText == null) BuildDefaultUi();
            if (ServiceLocator.TryGet<IEventBus>(out _bus) && _bus != null)
            {
                _bus.Subscribe<ResourceChangedEvent>(OnChanged);
                _bus.Subscribe<HQHealthChangedEvent>(OnHQ);
                _bus.Subscribe<PanicChangedEvent>(OnPanic);
                _bus.Subscribe<WaveStartedEvent>(OnWave);
                _bus.Subscribe<WaveClearedEvent>(OnCleared);
                _bus.Subscribe<HQDestroyedEvent>(OnDestroyed);
                _bus.Subscribe<GameSavedEvent>(OnSaved);
                _bus.Subscribe<RiotStartedEvent>(OnRiot);
                _bus.Subscribe<CognitiveDissonanceChangedEvent>(OnDissonance);
                _bus.Subscribe<ReformEnactedEvent>(OnReformEnacted);
                _bus.Subscribe<ReformExplainedEvent>(OnReformExplained);
                _bus.Subscribe<FactionInfluenceChangedEvent>(OnFactionChanged);
                _bus.Subscribe<DroneFocusedEvent>(OnFocus);
                _bus.Subscribe<BuildingDestroyedEvent>(OnBuildingDestroyed);
            }
            Refresh();
            RefreshFactions();
        }

        private void OnDestroy()
        {
            if (_bus == null) return;
            _bus.Unsubscribe<ResourceChangedEvent>(OnChanged);
            _bus.Unsubscribe<HQHealthChangedEvent>(OnHQ);
            _bus.Unsubscribe<PanicChangedEvent>(OnPanic);
            _bus.Unsubscribe<WaveStartedEvent>(OnWave);
            _bus.Unsubscribe<WaveClearedEvent>(OnCleared);
            _bus.Unsubscribe<HQDestroyedEvent>(OnDestroyed);
            _bus.Unsubscribe<GameSavedEvent>(OnSaved);
            _bus.Unsubscribe<RiotStartedEvent>(OnRiot);
            _bus.Unsubscribe<CognitiveDissonanceChangedEvent>(OnDissonance);
            _bus.Unsubscribe<ReformEnactedEvent>(OnReformEnacted);
            _bus.Unsubscribe<ReformExplainedEvent>(OnReformExplained);
            _bus.Unsubscribe<FactionInfluenceChangedEvent>(OnFactionChanged);
            _bus.Unsubscribe<DroneFocusedEvent>(OnFocus);
            _bus.Unsubscribe<BuildingDestroyedEvent>(OnBuildingDestroyed);
        }

        private void OnChanged(ResourceChangedEvent e) { Refresh(); }
        private void OnHQ(HQHealthChangedEvent e) { if (_hqText != null) _hqText.text = "Штаб: " + Mathf.CeilToInt(e.Current) + "/" + Mathf.CeilToInt(e.Max); }
        private void OnPanic(PanicChangedEvent e) { if (_panicText != null) _panicText.text = "Паника: " + Mathf.RoundToInt(e.Panic) + "%"; }
        private void OnWave(WaveStartedEvent e) { SetStatus("Волна дронов №" + e.WaveNumber + "!"); }
        private void OnCleared(WaveClearedEvent e) { SetStatus("Победа: волна отбита."); }
        private void OnDestroyed(HQDestroyedEvent e) { SetStatus("Поражение: штаб уничтожен."); }
        private void OnSaved(GameSavedEvent e) { SetStatus("Игра сохранена."); }
        private void OnRiot(RiotStartedEvent e) { SetStatus("Бунт! Отключено здание: " + e.BuildingId); }
        private void Update()
        {
            // Глюк UI при диссонансе 30+ (IMP-003): лёгкий джиттер текстов.
            // Обратимо: ниже порога позиции возвращаются в базу точно.
            if (!_basePosCaptured) CaptureBasePos();
            AmbivalentSolipsism.Data.DistortionSettingsSO settings = GetDistortionSettings();
            float amp = 0f; float freq = 13f;
            if (settings != null && _dissonance >= settings.UiGlitchThreshold)
            {
                float intensity = Mathf.Clamp01((_dissonance - settings.UiGlitchThreshold) / 70f) + 0.3f;
                amp = settings.UiJitterAmplitude * intensity;
                freq = settings.UiJitterFrequency;
            }
            if (_factionsText != null && _factionsText.text == "FactionsText") RefreshFactions();
            ApplyJitter(_statusText, _statusBasePos, amp, freq, 0f);
            ApplyJitter(_dissonanceText, _dissonanceBasePos, amp, freq, 1.7f);
        }

        private void CaptureBasePos()
        {
            if (_statusText != null) _statusBasePos = _statusText.rectTransform.anchoredPosition;
            if (_dissonanceText != null) _dissonanceBasePos = _dissonanceText.rectTransform.anchoredPosition;
            _basePosCaptured = _statusText != null || _dissonanceText != null;
        }

        private static void ApplyJitter(Text text, Vector2 basePos, float amp, float freq, float phase)
        {
            if (text == null) return;
            if (amp <= 0f) { if (text.rectTransform.anchoredPosition != basePos) text.rectTransform.anchoredPosition = basePos; return; }
            float x = Mathf.Sin(Time.time * freq + phase) * amp;
            float y = Mathf.Cos(Time.time * freq * 0.83f + phase) * amp * 0.6f;
            text.rectTransform.anchoredPosition = basePos + new Vector2(x, y);
        }

        private static AmbivalentSolipsism.Data.DistortionSettingsSO GetDistortionSettings()
        {
            return ServiceLocator.TryGet<AmbivalentSolipsism.Data.GameDataCatalogSO>(out AmbivalentSolipsism.Data.GameDataCatalogSO catalog) && catalog != null
                ? catalog.DistortionSettings : null;
        }

        private void OnDissonance(CognitiveDissonanceChangedEvent e)
        {
            _dissonance = e.Dissonance;
            if (_dissonanceText == null) return;
            string hint = "";
            if (ServiceLocator.TryGet<IReformService>(out IReformService reforms) && reforms != null && reforms.UnexplainedContradictions > 0)
                hint = " — объясните противоречия через Слово";
            _dissonanceText.text = "Диссонанс: " + Mathf.RoundToInt(e.Dissonance) + "%" + (e.Dissonance >= 70f ? "  (!)" : "") + hint;
        }
        private void OnReformEnacted(ReformEnactedEvent e)
        {
            SetStatus("Реформа принята: " + e.ReformId);
            // Противоречивая реформа получает философскую вставку из данных:
            // Югатн объясняет стране (и игроку), почему две правды — не ошибка.
            if (!ServiceLocator.TryGet<AmbivalentSolipsism.Data.GameDataCatalogSO>(out AmbivalentSolipsism.Data.GameDataCatalogSO catalog) || catalog == null) return;
            AmbivalentSolipsism.Data.ReformDataSO reform = catalog.FindReform(e.ReformId);
            if (reform == null || reform.Contradicts == null || string.IsNullOrEmpty(reform.PhilosophyNote)) return;
            if (!ServiceLocator.TryGet<IReformService>(out IReformService reforms) || reforms == null) return;
            for (int i = 0; i < reform.Contradicts.Count; i++)
            {
                AmbivalentSolipsism.Data.ReformDataSO other = reform.Contradicts[i];
                if (other != null && reforms.IsActive(other.Id))
                {
                    SetStatus("Югатн: " + reform.PhilosophyNote);
                    return;
                }
            }
        }
        private void OnFactionChanged(FactionInfluenceChangedEvent e) { RefreshFactions(); }

        public void RefreshFactions()
        {
            if (_factionsText == null) return;
            if (!ServiceLocator.TryGet<AmbivalentSolipsism.Data.GameDataCatalogSO>(out AmbivalentSolipsism.Data.GameDataCatalogSO catalog) || catalog == null) return;
            if (!ServiceLocator.TryGet<IFactionService>(out IFactionService factions) || factions == null) return;
            System.Text.StringBuilder sb = new System.Text.StringBuilder("Фракции: ");
            for (int i = 0; i < catalog.Factions.Count; i++)
            {
                if (catalog.Factions[i] == null) continue;
                if (i > 0) sb.Append(" · ");
                sb.Append(catalog.Factions[i].DisplayName).Append(" ").Append(Mathf.RoundToInt(factions.GetInfluence(catalog.Factions[i].Id)));
            }
            _factionsText.text = sb.ToString();
        }
        private void OnReformExplained(ReformExplainedEvent e) { SetStatus("Слово объяснило реформу: " + e.ReformId); }
        private void OnFocus(DroneFocusedEvent e) { SetStatus("ПВО фокусируется: " + e.DroneId); }
        private void OnBuildingDestroyed(BuildingDestroyedEvent e) { SetStatus("Здание уничтожено: " + e.BuildingId); }

        private void SetStatus(string text) { if (_statusText != null) _statusText.text = text; }

        public void Refresh()
        {
            if (_resourcesText == null) return;
            if (!ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy) || economy == null) return;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < _resourceIds.Length; i++)
            {
                if (i > 0) sb.Append("   ");
                sb.Append(_resourceNames[i]).Append(": ").Append(Mathf.FloorToInt(economy.Get(_resourceIds[i])));
            }
            _resourcesText.text = sb.ToString();
        }

        private void BuildDefaultUi()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject eventGo = new GameObject("EventSystem");
            eventGo.AddComponent<EventSystem>();
            eventGo.AddComponent<InputSystemUIInputModule>();

            GameObject canvasGo = new GameObject("Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            _resourcesText = CreateText(canvasGo.transform, "ResourcesText", new Vector2(0f, -18f), font, 18);
            _hqText = CreateText(canvasGo.transform, "HQText", new Vector2(0f, -44f), font, 16);
            _panicText = CreateText(canvasGo.transform, "PanicText", new Vector2(0f, -68f), font, 16);
            _statusText = CreateText(canvasGo.transform, "StatusText", new Vector2(0f, -92f), font, 16);
            _dissonanceText = CreateText(canvasGo.transform, "DissonanceText", new Vector2(0f, -116f), font, 16);
            _dissonanceText.text = "Диссонанс: 0%";
            _factionsText = CreateText(canvasGo.transform, "FactionsText", new Vector2(0f, -140f), font, 14);

            GameObject panelGo = new GameObject("StrategyPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelGo.AddComponent<StrategyPanel>();

            CreateButton(canvasGo.transform, "Центр Сбора", new Vector2(-330f, 42f), font, StrategyButtonAction.SelectBuilding, "gathering_center");
            CreateButton(canvasGo.transform, "Пекарня", new Vector2(-215f, 42f), font, StrategyButtonAction.SelectBuilding, "bakery");
            CreateButton(canvasGo.transform, "Мастерская", new Vector2(-100f, 42f), font, StrategyButtonAction.SelectBuilding, "workshop");
            CreateButton(canvasGo.transform, "ПВО", new Vector2(15f, 42f), font, StrategyButtonAction.SelectBuilding, "air_defense");
            CreateButton(canvasGo.transform, "Указ: Рынок", new Vector2(140f, 42f), font, StrategyButtonAction.ActivateDecree, null);
            CreateButton(canvasGo.transform, "Речь: Надежда", new Vector2(265f, 42f), font, StrategyButtonAction.PerformSpeech, null);
            CreateButton(canvasGo.transform, "Налог −", new Vector2(-330f, 88f), font, StrategyButtonAction.TaxDown, null);
            CreateButton(canvasGo.transform, "Налог +", new Vector2(-215f, 88f), font, StrategyButtonAction.TaxUp, null);
            CreateButton(canvasGo.transform, "Ферма", new Vector2(-100f, 88f), font, StrategyButtonAction.SelectBuilding, "farm");
            CreateButton(canvasGo.transform, "Отмена", new Vector2(370f, 42f), font, StrategyButtonAction.ClearSelection, null);
            CreateButton(canvasGo.transform, "Мельница", new Vector2(15f, 88f), font, StrategyButtonAction.SelectBuilding, "mill");
            CreateButton(canvasGo.transform, "Сохранить", new Vector2(140f, 88f), font, StrategyButtonAction.Save, null);
            CreateButton(canvasGo.transform, "Загрузить", new Vector2(265f, 88f), font, StrategyButtonAction.Load, null);
            CreateButton(canvasGo.transform, "Реф: Центр.", new Vector2(-330f, 134f), font, StrategyButtonAction.EnactReform, "reform_centralization");
            CreateButton(canvasGo.transform, "Реф: Либер.", new Vector2(-215f, 134f), font, StrategyButtonAction.EnactReform, "reform_liberalization");
            CreateButton(canvasGo.transform, "Реф: Слова", new Vector2(-100f, 134f), font, StrategyButtonAction.EnactReform, "reform_word_institute");
            CreateButton(canvasGo.transform, "Речь: Порядок", new Vector2(15f, 134f), font, StrategyButtonAction.PerformOrderSpeech, null);
            CreateButton(canvasGo.transform, "Речь: Амбивал.", new Vector2(130f, 134f), font, StrategyButtonAction.PerformAmbivalentSpeech, null);
            CreateButton(canvasGo.transform, "В Ульяновск", new Vector2(245f, 134f), font, StrategyButtonAction.GoStealth, null);
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchoredPos, Font font, int fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(1000f, 26f);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = name;
            return text;
        }

        private static void CreateButton(Transform parent, string label, Vector2 anchoredPos, Font font, StrategyButtonAction action, string buildingId)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(108f, 36f);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.2f, 0.22f, 0.28f, 0.95f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            StrategyButton strategyButton = go.AddComponent<StrategyButton>();
            strategyButton.Configure(action, buildingId);

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            Text text = textGo.AddComponent<Text>();
            text.font = font;
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontSize = 12;
        }
    }
}
