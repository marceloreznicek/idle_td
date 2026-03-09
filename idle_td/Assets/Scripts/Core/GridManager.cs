using System.Collections.Generic;
using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Manages the 6×8 TD grid. Reads dimensions from Balance/grid.csv.
    /// Provides cell lookup, occupancy management, and neighbor queries
    /// used by tower placement and A* pathfinding.
    /// </summary>
    public class GridManager : IService
    {
        private GridCell[,] _cells;
        private int _columns;
        private int _rows;
        private float _cellSize;
        private Vector3 _originOffset;

        public int Columns => _columns;
        public int Rows => _rows;
        public float CellSize => _cellSize;

        public void Initialize()
        {
            LoadBalanceParams();
            CreateGrid();
        }

        public void Shutdown()
        {
            _cells = null;
        }

        private void LoadBalanceParams()
        {
            var table = CSVLoader.Get("grid");
            if (table == null)
            {
                Debug.LogError("[GridManager] Failed to load grid.csv. Using defaults (6×8, 1.0 cell size).");
                _columns = 6;
                _rows = 8;
                _cellSize = 1.0f;
                return;
            }

            _columns = table.HasRow("columns") ? table.GetInt("columns", "value") : 6;
            _rows = table.HasRow("rows") ? table.GetInt("rows", "value") : 8;
            _cellSize = table.HasRow("cell_size") ? table.GetFloat("cell_size", "value") : 1.0f;
        }

        private void CreateGrid()
        {
            _cells = new GridCell[_columns, _rows];

            // Center the grid horizontally; row 0 is at the bottom (gate side), row max is top (spawn side)
            _originOffset = new Vector3(
                -(_columns * _cellSize) / 2f + _cellSize / 2f,
                0f,
                -(_rows * _cellSize) / 2f + _cellSize / 2f
            );

            for (int x = 0; x < _columns; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    Vector3 worldPos = GridToWorld(x, y);
                    _cells[x, y] = new GridCell(x, y, worldPos);
                }
            }

            Debug.Log($"[GridManager] Grid created: {_columns}×{_rows}, cell size: {_cellSize}");
        }

        /// <summary>
        /// Converts grid coordinates to world position (center of cell).
        /// </summary>
        public Vector3 GridToWorld(int x, int y)
        {
            return new Vector3(
                _originOffset.x + x * _cellSize,
                0f,
                _originOffset.z + y * _cellSize
            );
        }

        /// <summary>
        /// Converts a world position to grid coordinates.
        /// Returns false if the position is outside the grid bounds.
        /// </summary>
        public bool WorldToGrid(Vector3 worldPos, out int x, out int y)
        {
            x = Mathf.RoundToInt((worldPos.x - _originOffset.x) / _cellSize);
            y = Mathf.RoundToInt((worldPos.z - _originOffset.z) / _cellSize);
            return IsInBounds(x, y);
        }

        /// <summary>
        /// Returns the cell at the given grid coordinates, or null if out of bounds.
        /// </summary>
        public GridCell GetCell(int x, int y)
        {
            if (!IsInBounds(x, y))
                return null;
            return _cells[x, y];
        }

        /// <summary>
        /// Returns true if the given grid coordinates are within bounds.
        /// </summary>
        public bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < _columns && y >= 0 && y < _rows;
        }

        /// <summary>
        /// Returns true if a tower can be placed at the given cell.
        /// A cell must be in bounds, not occupied, and not blocked.
        /// </summary>
        public bool CanPlaceTower(int x, int y)
        {
            var cell = GetCell(x, y);
            return cell != null && !cell.IsOccupied && !cell.IsBlocked;
        }

        /// <summary>
        /// Places a tower on the given cell. Returns false if placement is invalid.
        /// Publishes no events — the caller (TowerPlacer) handles events.
        /// </summary>
        public bool PlaceTower(int x, int y, int towerId)
        {
            var cell = GetCell(x, y);
            if (cell == null)
                return false;
            return cell.SetOccupied(towerId);
        }

        /// <summary>
        /// Removes a tower from the given cell.
        /// </summary>
        public void RemoveTower(int x, int y)
        {
            var cell = GetCell(x, y);
            cell?.ClearOccupied();
        }

        /// <summary>
        /// Gets the 4-directional neighbors of a cell (up, down, left, right).
        /// Used by A* pathfinding.
        /// </summary>
        public List<GridCell> GetNeighbors(int x, int y)
        {
            var neighbors = new List<GridCell>(4);

            if (IsInBounds(x - 1, y)) neighbors.Add(_cells[x - 1, y]);
            if (IsInBounds(x + 1, y)) neighbors.Add(_cells[x + 1, y]);
            if (IsInBounds(x, y - 1)) neighbors.Add(_cells[x, y - 1]);
            if (IsInBounds(x, y + 1)) neighbors.Add(_cells[x, y + 1]);

            return neighbors;
        }

        /// <summary>
        /// Gets all walkable neighbors of a cell (not occupied, not blocked).
        /// Used by A* pathfinding to find valid movement targets.
        /// </summary>
        public List<GridCell> GetWalkableNeighbors(int x, int y)
        {
            var neighbors = new List<GridCell>(4);

            if (IsInBounds(x - 1, y) && _cells[x - 1, y].IsWalkable) neighbors.Add(_cells[x - 1, y]);
            if (IsInBounds(x + 1, y) && _cells[x + 1, y].IsWalkable) neighbors.Add(_cells[x + 1, y]);
            if (IsInBounds(x, y - 1) && _cells[x, y - 1].IsWalkable) neighbors.Add(_cells[x, y - 1]);
            if (IsInBounds(x, y + 1) && _cells[x, y + 1].IsWalkable) neighbors.Add(_cells[x, y + 1]);

            return neighbors;
        }

        /// <summary>
        /// Returns all cells in the grid as a flat list.
        /// </summary>
        public List<GridCell> GetAllCells()
        {
            var cells = new List<GridCell>(_columns * _rows);
            for (int x = 0; x < _columns; x++)
                for (int y = 0; y < _rows; y++)
                    cells.Add(_cells[x, y]);
            return cells;
        }

        /// <summary>
        /// Resets all cells to unoccupied and unblocked.
        /// Used on prestige reset or game restart.
        /// </summary>
        public void ResetGrid()
        {
            if (_cells == null) return;

            for (int x = 0; x < _columns; x++)
                for (int y = 0; y < _rows; y++)
                {
                    _cells[x, y].ClearOccupied();
                    _cells[x, y].SetBlocked(false);
                }
        }
    }
}
