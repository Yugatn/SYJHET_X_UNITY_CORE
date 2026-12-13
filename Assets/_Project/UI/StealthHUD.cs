using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmbivalentSolipsism.UI
{
    // HUD стелс-сцены: только отображение состояния IStealthService и событий.
    // Как и ResourceHUD, строит greybox-интерфейс в рантайме, если поля не
    // назначены в сцене, — сцена итерации запускается без ручной настройки.
    public sealed class StealthHUD : MonoBehaviour
    {
        [SerializeField] private Text _zoneText;
        [SerializeField] private Text _reputationText;
        [SerializeField] private Text _detectionText;
        [SerializeField] private Text _statusText;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Text _exitButtonText;

        private IEventBus _bus;
        private float _pollTimer;
        private bool _built;

        private void Start()
        {
            if (_zoneText == null) BuildDefaultUi();
            if (ServiceLocator.TryGet<IEventBus>(out _bus) && _bus != null)
            {
                _bus.Subscribe<ReputationChangedEvent>(OnReputation);
                _bus.Subscribe<StealthDetectedEvent>(OnDetected);
                _bus.Subscribe<FightStartedEvent>(OnFight);
                _bus.Subscribe<FleeAttemptedEvent>(OnFlee);
                _bus.Subscribe<StealthCompletedEvent>(OnCompleted);
            }
            ShowDissonanceHint();
            Refresh(true);
        }

        private void OnDestroy()
        {
            if (_bus == null) return;
            _bus.Unsubscribe<ReputationChangedEvent>(OnReputation);
            _bus.Unsubscribe<StealthDetectedEvent>(OnDetected);
            _bus.Unsubscribe<FightStartedEvent>(OnFight);
            _bus.Unsubscribe<FleeAttemptedEvent>(OnFlee);
            _bus.Unsubscribe<StealthCompletedEvent>(OnCompleted);
        }

        private void Update()
        {
            _pollTimer -= Time.deltaTime;
            if (_pollTimer > 0f) return;
            _pollTimer = 0.1f;
            Refresh(false);
        }

        private void Refresh(bool force)
        {
            if (!ServiceLocator.TryGet<IStealthService>(out IStealthService stealth) || stealth == null) return;
            if (_zoneText != null) _zoneText.text = "Зона " + (stealth.ZoneIndex + 1) + "/3 · Репутация улицы: " + stealth.Reputation;
            if (_reputationText != null)
                _reputationText.text = stealth.MissionCompleted
                    ? (stealth.LastSuccess ? "Миссия выполнена. Улица вас запомнила." : "Миссия завершена, но улица не верит: бонуса не будет.")
                    : "A/D — движение · Shift — бег (шум) · Ctrl — красться · C — присесть · Q — отвлечь · E — драка";
            if (_detectionText != null)
                _detectionText.text = "Обнаружение: " + Mathf.RoundToInt(stealth.MaxDetection * 100f) + "%";
            if (_exitButtonText != null)
                _exitButtonText.text = stealth.MissionCompleted ? "Вернуться в стратегию" : "Уйти (побег: −20 репутации)";
        }

        // Подсказки по диссонансу: только презентация состояния, не логика.
        private void ShowDissonanceHint()
        {
            if (_statusText == null) return;
            if (!ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) || dissonance == null) return;
            if (!ServiceLocator.TryGet<AmbivalentSolipsism.Data.GameDataCatalogSO>(out AmbivalentSolipsism.Data.GameDataCatalogSO catalog) || catalog == null || catalog.DistortionSettings == null) return;
            if (dissonance.Dissonance >= catalog.DistortionSettings.PhantomThreshold)
                _statusText.text = "Диссонанс высок: часть укрытий здесь не существует. Тень в фиолетовой зоне выдаёт, свет прячет.";
            else if (dissonance.Dissonance >= catalog.DistortionSettings.UiGlitchThreshold)
                _statusText.text = "Реальность дрожит от диссонанса. В фиолетовой зоне правила укрытий перевёрнуты.";
        }

        private void OnReputation(ReputationChangedEvent e) { SetStatus("Репутация улицы: " + e.Reputation + " (" + (e.Delta >= 0 ? "+" : "") + e.Delta + ")"); Refresh(true); }
        private void OnDetected(StealthDetectedEvent e) { SetStatus("Вас заметили! Прячьтесь или бегите."); }
        private void OnFight(FightStartedEvent e) { SetStatus("Драка! Жмите E в ритм, чтобы вырваться без потери репутации."); }
        private void OnFlee(FleeAttemptedEvent e) { SetStatus("Югатн не бежит. Улица запомнила попытку: −20 репутации."); }
        private void OnCompleted(StealthCompletedEvent e)
        {
            SetStatus(e.Success ? "Воспоминание добыто. Слово усилено — осталось принять реформу." : "Миссия завершена без доверия улицы.");
            Refresh(true);
        }

        private void SetStatus(string text) { if (_statusText != null) _statusText.text = text; }

        private void OnExitClicked()
        {
            if (ServiceLocator.TryGet<IStealthService>(out IStealthService stealth) && stealth != null && !stealth.MissionCompleted)
            {
                stealth.AttemptFlee();
                return;
            }
            if (ServiceLocator.TryGet<IGameModeService>(out IGameModeService modes) && modes != null)
                modes.SwitchTo(GameMode.Strategy);
        }

        private void BuildDefaultUi()
        {
            if (_built) return;
            _built = true;
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject eventGo = new GameObject("EventSystem");
            eventGo.AddComponent<EventSystem>();
            eventGo.AddComponent<InputSystemUIInputModule>();

            GameObject canvasGo = new GameObject("Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            _zoneText = CreateText(canvasGo.transform, "ZoneText", new Vector2(0f, -18f), font, 18);
            _zoneText.text = "Ульяновск: Тени Прошлого";
            _detectionText = CreateText(canvasGo.transform, "DetectionText", new Vector2(0f, -44f), font, 16);
            _reputationText = CreateText(canvasGo.transform, "HelpText", new Vector2(0f, -68f), font, 14);
            _statusText = CreateText(canvasGo.transform, "StatusText", new Vector2(0f, -94f), font, 16);
            _statusText.text = "Три цели в финале: Университет · Квартира подруги · Библиотека. Назад пути нет.";

            GameObject buttonGo = new GameObject("Btn_Exit");
            buttonGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rect = buttonGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(330f, 42f);
            rect.sizeDelta = new Vector2(220f, 36f);
            Image image = buttonGo.AddComponent<Image>();
            image.color = new Color(0.2f, 0.22f, 0.28f, 0.95f);
            _exitButton = buttonGo.AddComponent<Button>();
            _exitButton.targetGraphic = image;
            _exitButton.onClick.AddListener(OnExitClicked);

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(buttonGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            _exitButtonText = textGo.AddComponent<Text>();
            _exitButtonText.font = font;
            _exitButtonText.text = "Уйти (побег: −20 репутации)";
            _exitButtonText.alignment = TextAnchor.MiddleCenter;
            _exitButtonText.color = Color.white;
            _exitButtonText.fontSize = 12;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchoredPos, Font font, int fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(1100f, 26f);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = name;
            return text;
        }
    }
}
