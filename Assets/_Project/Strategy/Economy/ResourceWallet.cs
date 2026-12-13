using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Save;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;

namespace AmbivalentSolipsism.Strategy.Economy
{
    public sealed class ResourceWallet : IEconomyService
    {
        private readonly Dictionary<string, float> _amounts = new Dictionary<string, float>();
        private readonly Dictionary<string, float> _caps = new Dictionary<string, float>();
        private readonly IEventBus _bus;

        public ResourceWallet(IEventBus bus, IEnumerable<ResourceDataSO> resources)
        {
            _bus = bus;
            if (resources == null) return;
            foreach (ResourceDataSO resource in resources)
            {
                if (resource == null) continue;
                _amounts[resource.Id] = resource.StartingAmount;
                if (resource.StorageCap > 0f) _caps[resource.Id] = resource.StorageCap;
            }
        }

        public float Get(string resourceId)
        {
            return resourceId != null && _amounts.TryGetValue(resourceId, out float value) ? value : 0f;
        }

        public bool CanAfford(string resourceId, float amount) { return Get(resourceId) >= amount; }

        public bool CanAfford(IEnumerable<ResourceAmount> costs)
        {
            if (costs == null) return true;
            foreach (KeyValuePair<string, float> cost in ResourceAmountUtility.ToDictionary(costs))
                if (!CanAfford(cost.Key, cost.Value)) return false;
            return true;
        }

        public void Add(string resourceId, float amount)
        {
            if (resourceId == null || amount == 0f) return;
            float next = Get(resourceId) + amount;
            if (_caps.TryGetValue(resourceId, out float cap) && next > cap) next = cap;
            if (next < 0f) next = 0f;
            float delta = next - Get(resourceId);
            _amounts[resourceId] = next;
            if (delta != 0f) _bus?.Publish(new ResourceChangedEvent(resourceId, next, delta));
        }

        public bool Spend(string resourceId, float amount)
        {
            if (!CanAfford(resourceId, amount)) return false;
            Add(resourceId, -amount);
            return true;
        }

        public bool Spend(IEnumerable<ResourceAmount> costs)
        {
            if (!CanAfford(costs)) return false;
            foreach (KeyValuePair<string, float> cost in ResourceAmountUtility.ToDictionary(costs))
                Spend(cost.Key, cost.Value);
            return true;
        }

        public bool Add(IEnumerable<ResourceAmount> amounts)
        {
            if (amounts == null) return true;
            foreach (KeyValuePair<string, float> amount in ResourceAmountUtility.ToDictionary(amounts))
                Add(amount.Key, amount.Value);
            return true;
        }

        public List<ResourceEntry> ToSaveEntries()
        {
            List<ResourceEntry> entries = new List<ResourceEntry>();
            foreach (KeyValuePair<string, float> pair in _amounts)
                entries.Add(new ResourceEntry { Id = pair.Key, Amount = pair.Value });
            return entries;
        }

        public void LoadEntries(IEnumerable<ResourceEntry> entries)
        {
            if (entries == null) return;
            foreach (ResourceEntry entry in entries)
            {
                if (entry == null || entry.Id == null) continue;
                _amounts[entry.Id] = entry.Amount;
                _bus?.Publish(new ResourceChangedEvent(entry.Id, entry.Amount, 0f));
            }
        }

        public IReadOnlyDictionary<string, float> Snapshot() { return _amounts; }
    }
}
