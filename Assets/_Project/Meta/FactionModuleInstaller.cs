using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Meta
{
    // Модуль фракций сам регистрирует IFactionService (как модуль реформ):
    // STRATEGY/UI берут только интерфейс CORE из ServiceLocator.
    [DefaultExecutionOrder(-50)]
    public sealed class FactionModuleInstaller : MonoBehaviour
    {
        private void Start()
        {
            if (ServiceLocator.IsRegistered<IFactionService>()) return;
            if (!ServiceLocator.TryGet<IEventBus>(out IEventBus bus) || bus == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null) return;
            ServiceLocator.Register<IFactionService>(new FactionService(bus, catalog, catalog.FactionSettings));
        }
    }
}
