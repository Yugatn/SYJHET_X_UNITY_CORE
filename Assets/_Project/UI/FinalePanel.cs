using System.Collections.Generic;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmbivalentSolipsism.UI
{
    // Финальный выбор Акта III: три философские позиции и послесловие.
    // Панель только отображает IFinaleService и данные FinaleSettingsSO;
    // условия и последствия применяет META. После выбора игра не блокируется:
    // эпилог можно закрыть и продолжить свободную игру.
    public sealed class FinalePanel : MonoBehaviour
    {
        private GameObject _panelRoot;
        private Text _bodyText;
        private Text _toggleText;
        private readonly List<Button> _choiceButtons = new List<Button>();
        private readonly List<string> _choiceIds = new List<string>();
        private bool _open;
        private bool _built;
        private float _pollTimer;

        private void Start()
        {
            BuildUi();
            if (ServiceLocator.TryGet<IEventBus>(out IEventBus bus) && bus != null)
            {
                bus.Subscribe<FinaleChosenEvent>(OnFinaleChosen);
                bus.Subscribe<CognitiveDissonanceChangedEvent>(OnDissonanceChanged);
            }
        }

        private void OnDestroy()
        {
            if (ServiceLocator.TryGet<IEventBus>(out IEventBus bus) && bus != null)
            {
                bus.Unsubscribe<FinaleChosenEvent>(OnFinaleChosen);
                bus.Unsubscribe<CognitiveDissonanceChangedEvent>(OnDissonanceChanged);
            }
        }

        private void Update()
        {
            _pollTimer -= Time.deltaTime;
            if (_pollTimer > 0f) return;
            _pollTimer = 0.25f;
            RefreshToggle();
        }

        private void OnFinaleChosen(FinaleChosenEvent e)
        {
            _open = true;
            if (_panelRoot != null) _panelRoot.SetActive(true);
            RefreshBody();
            RefreshToggle();
        }

        private void OnDissonanceChanged(CognitiveDissonanceChangedEvent e)
        {
            RefreshToggle();
            if (_open) RefreshBody();
        }

        private void Toggle()
        {
            _open = !_open;
            if (_panelRoot != null) _panelRoot.SetActive(_open);
            if (_open) RefreshBody();
        }

        private void RefreshToggle()
        {
            if (_toggleText == null) return;
            bool available = ServiceLocator.TryGet<IFinaleService>(out IFinaleService finale) && finale != null && finale.Available;
            _toggleText.text = available ? "Финал" : "Финал ···";
        }

        private void RefreshBody()
        {
            if (_bodyText == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null || catalog.FinaleSettings == null)
            {
                _bodyText.text = "Финал недоступен: нет данных FinaleSettings в каталоге.";
                return;
            }
            FinaleSettingsSO settings = catalog.FinaleSettings;
            bool hasFinale = ServiceLocator.TryGet<IFinaleService>(out IFinaleService finale) && finale != null;

            if (hasFinale && !string.IsNullOrEmpty(finale.ChosenId))
            {
                FinalChoiceData chosen = settings.FindChoice(finale.ChosenId);
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine(chosen != null ? chosen.Title.ToUpperInvariant() : "ФИНАЛ");
                sb.AppendLine();
                if (chosen != null) sb.AppendLine(chosen.Epilogue);
                sb.AppendLine();
                if (!string.IsNullOrEmpty(settings.CreditsText)) sb.AppendLine(settings.CreditsText);
                if (ServiceLocator.TryGet<ICodexService>(out ICodexService codex) && codex != null && catalog.Codex != null)
                    sb.AppendLine().Append("Кодекс Амбивалентности собран: ").Append(codex.UnlockedIds.Count).Append(" из ").Append(catalog.Codex.Count).Append(".");
                _bodyText.text = sb.ToString();
                SetChoiceButtonsVisible(false);
                return;
            }

            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine("АКТ III. СОЛИПСИЗМ");
            text.AppendLine();
            if (!hasFinale || !finale.Available)
            {
                text.AppendLine("Аномалия ещё не заговорила. Удерживайте противоречия реформ,");
                text.AppendLine("пока диссонанс однажды не достигнет " + Mathf.RoundToInt(settings.DissonanceThreshold) + "%.");
                text.AppendLine("Тогда реальность задаст свой вопрос — и потребует ответа.");
            }
            else
            {
                text.AppendLine("Реальность треснула достаточно, чтобы задать вопрос:");
                text.AppendLine("чья правда будет жить дальше? Выбор нельзя отменить.");
            }
            _bodyText.text = text.ToString();
            SetChoiceButtonsVisible(hasFinale && finale.Available);
            RefreshChoiceButtons();
        }

        private void RefreshChoiceButtons()
        {
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null || catalog.FinaleSettings == null) return;
            bool hasFinale = ServiceLocator.TryGet<IFinaleService>(out IFinaleService finale) && finale != null;
            for (int i = 0; i < _choiceButtons.Count; i++)
            {
                Button button = _choiceButtons[i];
                if (button == null) continue;
                string id = i < _choiceIds.Count ? _choiceIds[i] : null;
                FinalChoiceData choice = id != null ? catalog.FinaleSettings.FindChoice(id) : null;
                Text label = button.GetComponentInChildren<Text>();
                if (label == null || choice == null) continue;
                bool can = hasFinale && finale.CanChoose(id);
                label.text = choice.Title + (can ? "" : " (условия не выполнены)");
                button.interactable = can;
            }
        }

        private void SetChoiceButtonsVisible(bool visible)
        {
            for (int i = 0; i < _choiceButtons.Count; i++)
                if (_choiceButtons[i] != null) _choiceButtons[i].gameObject.SetActive(visible);
        }

        private void OnChoiceClicked(string choiceId)
        {
            if (ServiceLocator.TryGet<IFinaleService>(out IFinaleService finale) && finale != null)
                finale.Choose(choiceId);
            RefreshBody();
        }

        private void BuildUi()
        {
            if (_built) return;
            _built = true;
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject eventGo = new GameObject("EventSystem");
                eventGo.AddComponent<EventSystem>();
                eventGo.AddComponent<InputSystemUIInputModule>();
            }

            GameObject canvasGo = new GameObject("FinaleCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 11;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject toggleGo = new GameObject("Btn_Finale");
            toggleGo.transform.SetParent(canvasGo.transform, false);
            RectTransform toggleRect = toggleGo.AddComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0.5f, 0f);
            toggleRect.anchorMax = new Vector2(0.5f, 0f);
            toggleRect.anchoredPosition = new Vector2(385f, 88f);
            toggleRect.sizeDelta = new Vector2(108f, 36f);
            Image toggleImage = toggleGo.AddComponent<Image>();
            toggleImage.color = new Color(0.30f, 0.16f, 0.22f, 0.95f);
            Button toggle = toggleGo.AddComponent<Button>();
            toggle.targetGraphic = toggleImage;
            toggle.onClick.AddListener(Toggle);
            _toggleText = CreateButtonLabel(toggleGo.transform, font, "Финал ···");

            _panelRoot = new GameObject("FinalePanelRoot");
            _panelRoot.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRect = _panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(780f, 460f);
            Image panelImage = _panelRoot.AddComponent<Image>();
            panelImage.color = new Color(0.09f, 0.06f, 0.11f, 0.97f);

            GameObject bodyGo = new GameObject("FinaleBody");
            bodyGo.transform.SetParent(_panelRoot.transform, false);
            RectTransform bodyRect = bodyGo.AddComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(26f, 120f);
            bodyRect.offsetMax = new Vector2(-26f, -22f);
            _bodyText = bodyGo.AddComponent<Text>();
            _bodyText.font = font;
            _bodyText.fontSize = 15;
            _bodyText.alignment = TextAnchor.UpperLeft;
            _bodyText.color = new Color(0.94f, 0.9f, 0.86f);
            _bodyText.text = "АКТ III. СОЛИПСИЗМ";

            if (ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) && catalog != null
                && catalog.FinaleSettings != null && catalog.FinaleSettings.Choices != null)
            {
                List<FinalChoiceData> choices = catalog.FinaleSettings.Choices;
                for (int i = 0; i < choices.Count; i++)
                {
                    FinalChoiceData choice = choices[i];
                    if (choice == null) continue;
                    string id = choice.Id;
                    GameObject buttonGo = new GameObject("Btn_Finale_" + id);
                    buttonGo.transform.SetParent(_panelRoot.transform, false);
                    RectTransform rect = buttonGo.AddComponent<RectTransform>();
                    rect.anchorMin = new Vector2(0.5f, 0f);
                    rect.anchorMax = new Vector2(0.5f, 0f);
                    rect.anchoredPosition = new Vector2(-190f + i * 190f, 62f);
                    rect.sizeDelta = new Vector2(176f, 40f);
                    Image image = buttonGo.AddComponent<Image>();
                    image.color = new Color(0.22f, 0.2f, 0.3f, 0.95f);
                    Button button = buttonGo.AddComponent<Button>();
                    button.targetGraphic = image;
                    button.onClick.AddListener(() => OnChoiceClicked(id));
                    CreateButtonLabel(buttonGo.transform, font, choice.Title);
                    _choiceButtons.Add(button);
                    _choiceIds.Add(id);
                    buttonGo.SetActive(false);
                }
            }

            GameObject closeGo = new GameObject("Btn_FinaleClose");
            closeGo.transform.SetParent(_panelRoot.transform, false);
            RectTransform closeRect = closeGo.AddComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.5f, 0f);
            closeRect.anchorMax = new Vector2(0.5f, 0f);
            closeRect.anchoredPosition = new Vector2(0f, 16f);
            closeRect.sizeDelta = new Vector2(176f, 32f);
            Image closeImage = closeGo.AddComponent<Image>();
            closeImage.color = new Color(0.18f, 0.18f, 0.22f, 0.95f);
            Button close = closeGo.AddComponent<Button>();
            close.targetGraphic = closeImage;
            close.onClick.AddListener(Toggle);
            CreateButtonLabel(closeGo.transform, font, "Продолжить игру");

            _panelRoot.SetActive(false);
        }

        private static Text CreateButtonLabel(Transform parent, Font font, string text)
        {
            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(parent, false);
            RectTransform rect = textGo.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text label = textGo.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.fontSize = 12;
            return label;
        }
    }
}
