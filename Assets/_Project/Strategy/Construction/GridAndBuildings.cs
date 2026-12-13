using System.Collections.Generic;
using AmbivalentSolipsism.Data;
using UnityEngine;

namespace AmbivalentSolipsism.Strategy.Construction
{
    public sealed class GridMap
    {
        private readonly HashSet<Vector2Int> _occupied = new HashSet<Vector2Int>();
        public int Width { get; }
        public int Height { get; }

        public GridMap(int width, int height) { Width = width; Height = height; }

        public bool InBounds(Vector2Int cell, Vector2Int size)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x + size.x <= Width && cell.y + size.y <= Height;
        }

        public bool IsFree(Vector2Int origin, Vector2Int size)
        {
            if (!InBounds(origin, size)) return false;
            for (int x = 0; x < size.x; x++)
                for (int y = 0; y < size.y; y++)
                    if (_occupied.Contains(new Vector2Int(origin.x + x, origin.y + y))) return false;
            return true;
        }

        public void Occupy(Vector2Int origin, Vector2Int size)
        {
            for (int x = 0; x < size.x; x++)
                for (int y = 0; y < size.y; y++)
                    _occupied.Add(new Vector2Int(origin.x + x, origin.y + y));
        }

        public void Free(Vector2Int origin, Vector2Int size)
        {
            for (int x = 0; x < size.x; x++)
                for (int y = 0; y < size.y; y++)
                    _occupied.Remove(new Vector2Int(origin.x + x, origin.y + y));
        }

        public Vector3 CellToWorld(Vector2Int cell) { return new Vector3(cell.x - Width / 2f + 0.5f, cell.y - Height / 2f + 0.5f, 0f); }
    }

    public sealed class BuildingInstance
    {
        public BuildingDataSO Data { get; }
        public Vector2Int GridPosition { get; }
        public float Health;
        public float BuildRemaining;
        public float DisabledTimer;
        public bool IsConstructed { get { return BuildRemaining <= 0f; } }
        public bool IsOperational { get { return IsConstructed && DisabledTimer <= 0f; } }

        public BuildingInstance(BuildingDataSO data, Vector2Int gridPosition)
        {
            Data = data;
            GridPosition = gridPosition;
            Health = data != null ? data.MaxHealth : 0f;
            BuildRemaining = data != null && !data.IsHeadquarters ? data.BuildSeconds : 0f;
        }
    }
}
