using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Meta
{
    // Модуль Кодекса сам регистрирует ICodexService (как модули реформ и
    // фракций): UI берёт только интерфейс CORE из ServiceLocator.
    [DefaultExecutionOrder(-50)]
    public sealed class CodexModuleInstaller : MonoBehaviour
    {
        private void Start()
        {
            if (ServiceLocator.IsRegistered<ICodexService>()) return;
            if (!ServiceLocator.TryGet<IEventBus>(out IEventBus bus) || bus == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null) return;
            ServiceLocator.Register<ICodexService>(new CodexService(bus, catalog));
        }
    }
}
