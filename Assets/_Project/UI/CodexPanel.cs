using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmbivalentSolipsism.UI
{
    // «Кодекс Амбивалентности» в меню: открытые тезисы читаются, закрытые
    // видны как запечатанные строки. Панель только отображает ICodexService
    // и каталог; прогресс открывает META по событиям шины.
    public sealed class CodexPanel : MonoBehaviour
    {
        private GameObject _panelRoot;
        private Text _bodyText;
        private bool _open;
        private bool _built;

        private void Start()
        {
            BuildUi();
            if (ServiceLocator.TryGet<IEventBus>(out IEventBus bus) && bus != null)
                bus.Subscribe<CodexUnlockedEvent>(OnCodexUnlocked);
        }

        private void OnDestroy()
        {
            if (ServiceLocator.TryGet<IEventBus>(out IEventBus bus) && bus != null)
                bus.Unsubscribe<CodexUnlockedEvent>(OnCodexUnlocked);
        }

        private void OnCodexUnlocked(CodexUnlockedEvent e)
        {
            if (_open) RefreshBody();
        }

        private void Toggle()
        {
            _open = !_open;
            if (_panelRoot != null) _panelRoot.SetActive(_open);
            if (_open) RefreshBody();
        }

        private void RefreshBody()
        {
            if (_bodyText == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null || catalog.Codex == null)
            {
                _bodyText.text = "Кодекс недоступен: каталог не зарегистрирован.";
                return;
            }
            bool hasService = ServiceLocator.TryGet<ICodexService>(out ICodexService codex) && codex != null;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("КОДЕКС АМБИВАЛЕНТНОСТИ");
            sb.AppendLine();
            for (int i = 0; i < catalog.Codex.Count; i++)
            {
                CodexEntryDataSO entry = catalog.Codex[i];
                if (entry == null) continue;
                bool unlocked = hasService && codex.IsUnlocked(entry.Id);
                if (unlocked)
                {
                    sb.Append(entry.Title).AppendLine();
                    sb.AppendLine(entry.Text);
                }
                else
                {
                    sb.AppendLine("— Запечатанный тезис —");
                    sb.AppendLine("Откроется действием, а не чтением.");
                }
                sb.AppendLine();
            }
            _bodyText.text = sb.ToString();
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

            GameObject canvasGo = new GameObject("CodexCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject buttonGo = new GameObject("Btn_Codex");
            buttonGo.transform.SetParent(canvasGo.transform, false);
            RectTransform buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0f);
            buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(385f, 134f);
            buttonRect.sizeDelta = new Vector2(108f, 36f);
            Image buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.color = new Color(0.25f, 0.2f, 0.32f, 0.95f);
            Button button = buttonGo.AddComponent<Button>();
            button.targetGraphic = buttonImage;
            button.onClick.AddListener(Toggle);

            GameObject buttonTextGo = new GameObject("Text");
            buttonTextGo.transform.SetParent(buttonGo.transform, false);
            RectTransform buttonTextRect = buttonTextGo.AddComponent<RectTransform>();
            buttonTextRect.anchorMin = Vector2.zero;
            buttonTextRect.anchorMax = Vector2.one;
            buttonTextRect.offsetMin = Vector2.zero;
            buttonTextRect.offsetMax = Vector2.zero;
            Text buttonText = buttonTextGo.AddComponent<Text>();
            buttonText.font = font;
            buttonText.text = "Кодекс";
            buttonText.alignment = TextAnchor.MiddleCenter;
            buttonText.color = Color.white;
            buttonText.fontSize = 12;

            _panelRoot = new GameObject("CodexPanelRoot");
            _panelRoot.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRect = _panelRoot.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(760f, 430f);
            Image panelImage = _panelRoot.AddComponent<Image>();
            panelImage.color = new Color(0.08f, 0.07f, 0.12f, 0.96f);

            GameObject bodyGo = new GameObject("CodexBody");
            bodyGo.transform.SetParent(_panelRoot.transform, false);
            RectTransform bodyRect = bodyGo.AddComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(24f, 20f);
            bodyRect.offsetMax = new Vector2(-24f, -20f);
            _bodyText = bodyGo.AddComponent<Text>();
            _bodyText.font = font;
            _bodyText.fontSize = 15;
            _bodyText.alignment = TextAnchor.UpperLeft;
            _bodyText.color = new Color(0.92f, 0.9f, 0.85f);
            _bodyText.text = "КОДЕКС АМБИВАЛЕНТНОСТИ";

            _panelRoot.SetActive(false);
        }
    }
}
