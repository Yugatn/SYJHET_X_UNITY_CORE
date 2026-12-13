using AmbivalentSolipsism.Core.Services;
using UnityEngine;

namespace AmbivalentSolipsism.UI
{
    // Кнопки панели вызывают публичные методы отсюда (Unity Button OnClick).
    // Всё взаимодействие — только через интерфейсы CORE и ServiceLocator.
    public sealed class StrategyPanel : MonoBehaviour
    {
        [SerializeField] private string _defaultDecreeId = "free_market";
        [SerializeField] private string _defaultSpeechId = "hope";
        [SerializeField] private string _orderSpeechId = "order";
        [SerializeField] private string _ambivalentSpeechId = "ambivalent";

        public void SelectBuilding(string buildingId)
        {
            if (ServiceLocator.TryGet<IPlacementSelectionService>(out IPlacementSelectionService selection) && selection != null)
                selection.SelectedBuildingId = buildingId;
        }

        public void ClearSelection()
        {
            if (ServiceLocator.TryGet<IPlacementSelectionService>(out IPlacementSelectionService selection) && selection != null)
                selection.SelectedBuildingId = null;
        }

        public void ActivateDefaultDecree()
        {
            if (ServiceLocator.TryGet<IDecreeService>(out IDecreeService decrees) && decrees != null)
                decrees.ActivateDecree(_defaultDecreeId);
        }

        public void IncreaseTax()
        {
            if (ServiceLocator.TryGet<ITaxService>(out ITaxService tax) && tax != null) tax.AdjustTax(GetTaxStep());
        }

        public void DecreaseTax()
        {
            if (ServiceLocator.TryGet<ITaxService>(out ITaxService tax) && tax != null) tax.AdjustTax(-GetTaxStep());
        }

        private float GetTaxStep()
        {
            if (ServiceLocator.TryGet<AmbivalentSolipsism.Data.GameDataCatalogSO>(out AmbivalentSolipsism.Data.GameDataCatalogSO catalog) && catalog != null
                && catalog.EconomySettings != null && catalog.EconomySettings.TaxStep > 0f)
                return catalog.EconomySettings.TaxStep;
            return 10f;
        }

        public void EnactReform(string reformId)
        {
            if (ServiceLocator.TryGet<IReformService>(out IReformService reforms) && reforms != null)
                reforms.EnactReform(reformId);
        }

        public void PerformAmbivalentSpeech()
        {
            if (ServiceLocator.TryGet<ISpeechService>(out ISpeechService speeches) && speeches != null)
                speeches.PerformSpeech(_ambivalentSpeechId);
        }

        public void PerformOrderSpeech()
        {
            if (ServiceLocator.TryGet<ISpeechService>(out ISpeechService speeches) && speeches != null)
                speeches.PerformSpeech(_orderSpeechId);
        }

        public void PerformDefaultSpeech()
        {
            if (ServiceLocator.TryGet<ISpeechService>(out ISpeechService speeches) && speeches != null)
                speeches.PerformSpeech(_defaultSpeechId);
        }

        // Переход в стелс — только через IGameModeService (META слушает шину):
        // кризис и петля подхватываются автоматически, UI слоёв не связывает.
        public void GoStealth()
        {
            if (ServiceLocator.TryGet<IGameModeService>(out IGameModeService modes) && modes != null)
                modes.SwitchTo(AmbivalentSolipsism.Core.GameMode.Stealth);
        }

        public void SaveGame()
        {
            if (ServiceLocator.TryGet<ISaveGameService>(out ISaveGameService save) && save != null) save.SaveGame();
        }

        public void LoadGame()
        {
            if (ServiceLocator.TryGet<ISaveGameService>(out ISaveGameService save) && save != null) save.LoadGame();
        }
    }
}
