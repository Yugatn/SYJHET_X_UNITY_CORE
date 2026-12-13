using UnityEngine;
using UnityEngine.UI;

namespace AmbivalentSolipsism.UI
{
    public enum StrategyButtonAction
    {
        SelectBuilding,
        ActivateDecree,
        PerformSpeech,
        TaxUp,
        ClearSelection,
        TaxDown,
        Save,
        Load,
        EnactReform,
        PerformOrderSpeech,
        PerformAmbivalentSpeech,
        GoStealth
    }

    // Runtime-привязка кнопки к StrategyPanel. Нужна потому, что listeners,
    // добавленные из Editor-скрипта кодом, не сериализуются в сцену.
    [RequireComponent(typeof(Button))]
    public sealed class StrategyButton : MonoBehaviour
    {
        [SerializeField] private StrategyButtonAction _action;
        [SerializeField] private string _buildingId;

        public void Configure(StrategyButtonAction action, string buildingId)
        {
            _action = action;
            _buildingId = buildingId;
        }

        private void Start()
        {
            StrategyPanel panel = GetComponentInParent<StrategyPanel>();
            if (panel == null)
            {
                panel = FindFirstObjectByType<StrategyPanel>();
                if (panel == null) return;
            }
            Button button = GetComponent<Button>();
            switch (_action)
            {
                case StrategyButtonAction.SelectBuilding:
                    string id = _buildingId;
                    button.onClick.AddListener(() => panel.SelectBuilding(id));
                    break;
                case StrategyButtonAction.ActivateDecree:
                    button.onClick.AddListener(() => panel.ActivateDefaultDecree());
                    break;
                case StrategyButtonAction.PerformSpeech:
                    button.onClick.AddListener(() => panel.PerformDefaultSpeech());
                    break;
                case StrategyButtonAction.ClearSelection:
                    button.onClick.AddListener(() => panel.ClearSelection());
                    break;
                case StrategyButtonAction.TaxUp:
                    button.onClick.AddListener(() => panel.IncreaseTax());
                    break;
                case StrategyButtonAction.TaxDown:
                    button.onClick.AddListener(() => panel.DecreaseTax());
                    break;
                case StrategyButtonAction.EnactReform:
                    string reformId = _buildingId;
                    button.onClick.AddListener(() => panel.EnactReform(reformId));
                    break;
                case StrategyButtonAction.GoStealth:
                    button.onClick.AddListener(() => panel.GoStealth());
                    break;
                case StrategyButtonAction.PerformAmbivalentSpeech:
                    button.onClick.AddListener(() => panel.PerformAmbivalentSpeech());
                    break;
                case StrategyButtonAction.PerformOrderSpeech:
                    button.onClick.AddListener(() => panel.PerformOrderSpeech());
                    break;
                case StrategyButtonAction.Save:
                    button.onClick.AddListener(() => panel.SaveGame());
                    break;
                case StrategyButtonAction.Load:
                    button.onClick.AddListener(() => panel.LoadGame());
                    break;
            }
        }
    }
}
