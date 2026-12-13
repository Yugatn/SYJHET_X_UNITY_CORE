using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Meta
{
    // Модуль финала сам регистрирует IFinaleService (паттерн модулей проекта):
    // UI берёт только интерфейс CORE из ServiceLocator.
    [DefaultExecutionOrder(-50)]
    public sealed class FinaleModuleInstaller : MonoBehaviour
    {
        private void Start()
        {
            if (ServiceLocator.IsRegistered<IFinaleService>()) return;
            if (!ServiceLocator.TryGet<IEventBus>(out IEventBus bus) || bus == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null) return;
            ServiceLocator.Register<IFinaleService>(new FinaleService(bus, catalog));
        }
    }
}
