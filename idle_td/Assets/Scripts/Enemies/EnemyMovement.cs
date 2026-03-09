using System.Collections.Generic;
using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Enemies
{
    /// <summary>
    /// Moves an enemy along an A* path from spawn to the city gate.
    /// Requests a path from Pathfinder on setup, then follows it cell by cell.
    /// Speed comes from EnemyData (cells per second, multiplied by grid cell size).
    /// When the enemy reaches the gate (last cell in path at row 0), calls EnemyBase.ReachGate().
    /// </summary>
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyMovement : MonoBehaviour
    {
        private EnemyBase _enemy;
        private List<GridCell> _path;
        private int _currentPathIndex;
        private float _worldSpeed;
        private bool _hasPath;

        private void Awake()
        {
            _enemy = GetComponent<EnemyBase>();
        }

        /// <summary>
        /// Sets up movement with a precomputed path and speed from EnemyData.
        /// Called by WaveSpawner after EnemyBase.Setup().
        /// </summary>
        public void SetPath(List<GridCell> path)
        {
            _path = path;
            _currentPathIndex = 0;
            _hasPath = path != null && path.Count > 0;

            if (_hasPath)
            {
                // Position at start of path
                transform.position = _path[0].WorldPosition;

                // If path has more than one cell, start moving to the next one
                if (_path.Count > 1)
                    _currentPathIndex = 1;
            }

            // Calculate world speed: EnemyData speed is in cells/sec, multiply by cell size
            float cellSize = 1f;
            if (ServiceLocator.TryGet<GridManager>(out var grid))
                cellSize = grid.CellSize;

            _worldSpeed = (_enemy.Data?.Speed ?? 1f) * cellSize;
        }

        private void Update()
        {
            if (!_hasPath || !_enemy.IsAlive) return;
            if (_path == null || _currentPathIndex >= _path.Count) return;

            Vector3 targetPos = _path[_currentPathIndex].WorldPosition;
            float step = _worldSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

            // Face movement direction
            Vector3 direction = (targetPos - transform.position);
            if (direction.sqrMagnitude > 0.001f)
                transform.forward = direction.normalized;

            // Check if reached current waypoint
            float distSqr = (targetPos - transform.position).sqrMagnitude;
            if (distSqr < 0.001f)
            {
                _currentPathIndex++;

                // Check if reached the end of the path (gate)
                if (_currentPathIndex >= _path.Count)
                {
                    _hasPath = false;
                    _enemy.ReachGate();
                }
            }
        }

        /// <summary>
        /// Recalculates the path from the current position to the gate.
        /// Used when towers are placed/sold and paths change mid-movement.
        /// </summary>
        public void RecalculatePath(Pathfinder pathfinder)
        {
            if (!_enemy.IsAlive || pathfinder == null) return;

            if (!ServiceLocator.TryGet<GridManager>(out var grid)) return;

            // Find the closest grid cell to current position
            if (!grid.WorldToGrid(transform.position, out int currentX, out int currentY))
                return;

            var newPath = pathfinder.FindPathToGate(currentX, currentY);
            if (newPath != null && newPath.Count > 0)
            {
                _path = newPath;
                _currentPathIndex = 0;

                // Skip cells we've already passed through (find nearest cell in new path)
                float closestDist = float.MaxValue;
                int closestIndex = 0;
                for (int i = 0; i < _path.Count; i++)
                {
                    float dist = Vector3.Distance(transform.position, _path[i].WorldPosition);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        closestIndex = i;
                    }
                }
                _currentPathIndex = closestIndex;
                _hasPath = true;
            }
        }

        public bool HasPath => _hasPath;
        public int RemainingWaypoints => _path != null ? _path.Count - _currentPathIndex : 0;
    }
}
