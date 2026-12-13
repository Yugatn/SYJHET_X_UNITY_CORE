using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Reforms
{
    // Модуль REFORMS сам регистрирует свои сервисы (модульность §5.2 ТЗ):
    // STRATEGY не ссылается на REFORMS, потребитель берёт IReformService
    // из ServiceLocator. Start, а не Awake: к этому моменту StrategyBootstrap
    // уже зарегистрировал IEventBus, IEconomyService и каталог.
    [DefaultExecutionOrder(-50)]
    public sealed class ReformModuleInstaller : MonoBehaviour
    {
        private void Start()
        {
            if (ServiceLocator.IsRegistered<IReformService>()) return;
            if (!ServiceLocator.TryGet<IEventBus>(out IEventBus bus) || bus == null) return;
            if (!ServiceLocator.TryGet<IEconomyService>(out IEconomyService economy) || economy == null) return;
            if (!ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) || catalog == null) return;

            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ReformService reforms = new ReformService(economy, catalog, bus, dissonance, catalog.ReformSettings);
            ServiceLocator.Register<ICognitiveDissonanceService>(dissonance);
            ServiceLocator.Register<IReformService>(reforms);
        }
    }
}
