using System.Collections.Generic;
using IdleTD.Core;
using UnityEngine;

namespace IdleTD.Enemies
{
    /// <summary>
    /// A* pathfinding on the TD grid. Finds paths from spawn (top rows)
    /// to the city gate (bottom rows), navigating around tower obstacles.
    /// Towers block pathing per GDD — zombies must route around them.
    /// </summary>
    public class Pathfinder
    {
        private readonly GridManager _grid;
        private Dictionary<(int, int), PathNode> _nodePool;

        public Pathfinder(GridManager grid)
        {
            _grid = grid;
            _nodePool = new Dictionary<(int, int), PathNode>();
        }

        /// <summary>
        /// Finds the shortest path from (startX, startY) to (endX, endY)
        /// using A* with Manhattan distance heuristic.
        /// Returns a list of GridCells from start to end, or null if no path exists.
        /// </summary>
        public List<GridCell> FindPath(int startX, int startY, int endX, int endY)
        {
            if (!_grid.IsInBounds(startX, startY) || !_grid.IsInBounds(endX, endY))
                return null;

            var startCell = _grid.GetCell(startX, startY);
            var endCell = _grid.GetCell(endX, endY);

            if (startCell == null || endCell == null)
                return null;

            ResetNodes();

            var startNode = GetOrCreateNode(startCell);
            var endNode = GetOrCreateNode(endCell);

            startNode.GCost = 0;
            startNode.HCost = ManhattanDistance(startX, startY, endX, endY);

            var openSet = new List<PathNode> { startNode };
            var closedSet = new HashSet<(int, int)>();

            while (openSet.Count > 0)
            {
                var current = GetLowestFCostNode(openSet);

                if (current.X == endX && current.Y == endY)
                    return ReconstructPath(current);

                openSet.Remove(current);
                closedSet.Add((current.X, current.Y));

                var neighbors = _grid.GetWalkableNeighbors(current.X, current.Y);
                foreach (var neighborCell in neighbors)
                {
                    var key = (neighborCell.X, neighborCell.Y);
                    if (closedSet.Contains(key))
                        continue;

                    var neighborNode = GetOrCreateNode(neighborCell);
                    float tentativeGCost = current.GCost + 1f; // Uniform cost: 1 per step

                    if (tentativeGCost < neighborNode.GCost)
                    {
                        neighborNode.Parent = current;
                        neighborNode.GCost = tentativeGCost;
                        neighborNode.HCost = ManhattanDistance(neighborCell.X, neighborCell.Y, endX, endY);

                        if (!openSet.Contains(neighborNode))
                            openSet.Add(neighborNode);
                    }
                }
            }

            // No path found
            return null;
        }

        /// <summary>
        /// Checks whether a path exists from (startX, startY) to (endX, endY)
        /// without allocating the full path. Used to validate tower placement
        /// doesn't block all routes before committing.
        /// </summary>
        public bool HasPath(int startX, int startY, int endX, int endY)
        {
            return FindPath(startX, startY, endX, endY) != null;
        }

        /// <summary>
        /// Validates that at least one path exists from any top-row cell
        /// to any bottom-row cell. Used to prevent tower placements that
        /// would completely block zombie pathing.
        /// </summary>
        public bool HasAnySpawnToGatePath()
        {
            int topRow = _grid.Rows - 1;
            int bottomRow = 0;

            // Try each top-row cell as a start, each bottom-row cell as a goal
            for (int startX = 0; startX < _grid.Columns; startX++)
            {
                var startCell = _grid.GetCell(startX, topRow);
                if (startCell == null || !startCell.IsWalkable)
                    continue;

                for (int endX = 0; endX < _grid.Columns; endX++)
                {
                    var endCell = _grid.GetCell(endX, bottomRow);
                    if (endCell == null || !endCell.IsWalkable)
                        continue;

                    if (HasPath(startX, topRow, endX, bottomRow))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Finds path from a specific spawn cell to the nearest reachable gate cell.
        /// Tries all bottom-row cells and returns the shortest path found.
        /// </summary>
        public List<GridCell> FindPathToGate(int startX, int startY)
        {
            int bottomRow = 0;
            List<GridCell> bestPath = null;

            for (int endX = 0; endX < _grid.Columns; endX++)
            {
                var endCell = _grid.GetCell(endX, bottomRow);
                if (endCell == null || !endCell.IsWalkable)
                    continue;

                var path = FindPath(startX, startY, endX, bottomRow);
                if (path != null && (bestPath == null || path.Count < bestPath.Count))
                    bestPath = path;
            }

            return bestPath;
        }

        private PathNode GetOrCreateNode(GridCell cell)
        {
            var key = (cell.X, cell.Y);
            if (!_nodePool.TryGetValue(key, out var node))
            {
                node = new PathNode(cell);
                _nodePool[key] = node;
            }
            return node;
        }

        private void ResetNodes()
        {
            foreach (var node in _nodePool.Values)
                node.Reset();
        }

        private static float ManhattanDistance(int x1, int y1, int x2, int y2)
        {
            return Mathf.Abs(x1 - x2) + Mathf.Abs(y1 - y2);
        }

        private static PathNode GetLowestFCostNode(List<PathNode> openSet)
        {
            var best = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].FCost < best.FCost ||
                    (Mathf.Approximately(openSet[i].FCost, best.FCost) && openSet[i].HCost < best.HCost))
                {
                    best = openSet[i];
                }
            }
            return best;
        }

        private static List<GridCell> ReconstructPath(PathNode endNode)
        {
            var path = new List<GridCell>();
            var current = endNode;
            while (current != null)
            {
                path.Add(current.Cell);
                current = current.Parent;
            }
            path.Reverse();
            return path;
        }
    }
}
