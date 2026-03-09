using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Represents a single cell in the TD grid.
    /// Tracks occupancy state for tower placement and pathfinding.
    /// </summary>
    public class GridCell
    {
        public int X { get; }
        public int Y { get; }
        public Vector3 WorldPosition { get; }
        public bool IsOccupied { get; private set; }
        public bool IsWalkable => !IsOccupied && !IsBlocked;
        public bool IsBlocked { get; private set; }

        private int _occupantId;

        public GridCell(int x, int y, Vector3 worldPosition)
        {
            X = x;
            Y = y;
            WorldPosition = worldPosition;
            IsOccupied = false;
            IsBlocked = false;
            _occupantId = -1;
        }

        /// <summary>
        /// Marks this cell as occupied by a tower. Returns false if already occupied or blocked.
        /// </summary>
        public bool SetOccupied(int towerId)
        {
            if (IsOccupied || IsBlocked)
                return false;

            IsOccupied = true;
            _occupantId = towerId;
            return true;
        }

        /// <summary>
        /// Clears occupancy, making the cell available for placement again.
        /// </summary>
        public void ClearOccupied()
        {
            IsOccupied = false;
            _occupantId = -1;
        }

        /// <summary>
        /// Gets the tower ID occupying this cell, or -1 if empty.
        /// </summary>
        public int GetOccupantId()
        {
            return _occupantId;
        }

        /// <summary>
        /// Permanently blocks this cell (e.g., spawn points, gate area).
        /// Blocked cells cannot have towers placed on them.
        /// </summary>
        public void SetBlocked(bool blocked)
        {
            IsBlocked = blocked;
        }
    }
}
