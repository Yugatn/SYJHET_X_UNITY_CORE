using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy.Economy;
using AmbivalentSolipsism.Strategy.Speeches;

namespace AmbivalentSolipsism.Strategy.Decrees
{
    public sealed class DecreeService : IDecreeService
    {
        private readonly ResourceWallet _wallet;
        private readonly GameDataCatalogSO _catalog;
        private readonly IEventBus _bus;
        private readonly PanicService _panic;
        private DecreeDataSO _active;
        private float _remaining;

        public string ActiveDecreeId { get { return _active != null ? _active.Id : null; } }
        public float ProductionMultiplier { get { return _active != null ? _active.ProductionMultiplier : 1f; } }
        public DecreeDataSO Active { get { return _active; } }

        public DecreeService(ResourceWallet wallet, GameDataCatalogSO catalog, IEventBus bus, PanicService panic = null)
        {
            _wallet = wallet; _catalog = catalog; _bus = bus; _panic = panic;
        }

        public bool ActivateDecree(string decreeId)
        {
            DecreeDataSO data = _catalog != null ? _catalog.FindDecree(decreeId) : null;
            if (data == null) return false;
            if (_active != null && _active.ExclusiveGroup == data.ExclusiveGroup && _active.Id != data.Id) return false;
            if (!_wallet.Spend(ResourceIds.Word, data.CostWord)) return false;
            _active = data;
            _remaining = data.DurationSeconds;
            _panic?.Add(data.PanicDelta);
            _bus?.Publish(new DecreeActivatedEvent(data.Id));
            return true;
        }

        public void RestoreActive(string decreeId)
        {
            _active = _catalog != null ? _catalog.FindDecree(decreeId) : null;
            _remaining = _active != null ? _active.DurationSeconds : 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_active == null) return;
            if (_active.DurationSeconds <= 0f) return;
            _remaining -= deltaTime;
            if (_remaining <= 0f) _active = null;
        }
    }
}
