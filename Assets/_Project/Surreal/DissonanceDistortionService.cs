using System.Collections.Generic;
using AmbivalentSolipsism.Core.Events;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Surreal
{
    // Искажения мира при высоком диссонансе (IMP-003): уровень 2 — краткие
    // дубли зданий, уровень 3 — фантомные здания на 5 секунд. Некликабельно:
    // это голые спрайты без коллайдеров и логики. При снижении диссонанса
    // спавн прекращается, живые эффекты доживают свой срок и исчезают.
    public sealed class DissonanceDistortionService : MonoBehaviour
    {
        private sealed class Fx
        {
            public GameObject Go;
            public float Until;
        }

        private readonly List<Fx> _fx = new List<Fx>();
        private readonly List<Vector2> _buildingPositions = new List<Vector2>();
        private IEventBus _bus;
        private float _duplicateTimer;
        private float _phantomTimer;
        private Sprite _sprite;

        private void Update()
        {
            EnsureBus();
            DistortionSettingsSO settings = GetSettings();
            if (settings == null) return;
            if (!ServiceLocator.TryGet<ICognitiveDissonanceService>(out ICognitiveDissonanceService dissonance) || dissonance == null) return;

            int level = DistortionCalculator.Level(dissonance.Dissonance, settings);
            float now = Time.time;

            if (level >= 2 && _buildingPositions.Count > 0)
            {
                _duplicateTimer -= Time.deltaTime;
                if (_duplicateTimer <= 0f)
                {
                    _duplicateTimer = settings.DuplicateIntervalSeconds;
                    Vector2 pos = _buildingPositions[Random.Range(0, _buildingPositions.Count)];
                    Spawn(pos + new Vector2(0.35f, 0.25f), new Color(1f, 1f, 1f, 0.35f), Vector2.one * 0.9f, settings.DuplicateLifetimeSeconds);
                }
            }

            if (level >= 3)
            {
                _phantomTimer -= Time.deltaTime;
                if (_phantomTimer <= 0f)
                {
                    _phantomTimer = settings.PhantomSpawnIntervalSeconds;
                    Spawn(RandomCellWorld(), new Color(0.65f, 0.5f, 0.9f, 0.4f), Vector2.one * 0.9f, settings.PhantomLifetimeSeconds);
                }
            }

            for (int i = _fx.Count - 1; i >= 0; i--)
            {
                if (now < _fx[i].Until) continue;
                Destroy(_fx[i].Go);
                _fx.RemoveAt(i);
            }
        }

        private void EnsureBus()
        {
            if (_bus != null) return;
            if (!ServiceLocator.TryGet<IEventBus>(out _bus) || _bus == null) return;
            _bus.Subscribe<BuildingPlacedEvent>(OnBuildingPlaced);
        }

        private void OnBuildingPlaced(BuildingPlacedEvent e)
        {
            _buildingPositions.Add(CellToWorld(e.GridX, e.GridY));
        }

        private Vector2 RandomCellWorld()
        {
            EconomySettingsSO eco = GetEconomySettings();
            int w = eco != null ? eco.GridWidth : 16;
            int h = eco != null ? eco.GridHeight : 12;
            return CellToWorld(Random.Range(0, w), Random.Range(0, h));
        }

        private Vector2 CellToWorld(int gridX, int gridY)
        {
            EconomySettingsSO eco = GetEconomySettings();
            int w = eco != null ? eco.GridWidth : 16;
            int h = eco != null ? eco.GridHeight : 12;
            return new Vector2(gridX - w / 2f + 0.5f, gridY - h / 2f + 0.5f);
        }

        private static DistortionSettingsSO GetSettings()
        {
            return ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) && catalog != null
                ? catalog.DistortionSettings : null;
        }

        private static EconomySettingsSO GetEconomySettings()
        {
            return ServiceLocator.TryGet<GameDataCatalogSO>(out GameDataCatalogSO catalog) && catalog != null
                ? catalog.EconomySettings : null;
        }

        private void Spawn(Vector2 pos, Color color, Vector2 scale, float lifetime)
        {
            if (_sprite == null)
            {
                Texture2D texture = new Texture2D(1, 1);
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                _sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            }
            GameObject go = new GameObject("DistortionFx");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = _sprite;
            renderer.color = color;
            renderer.sortingOrder = 5;
            _fx.Add(new Fx { Go = go, Until = Time.time + lifetime });
        }
    }
}
