using IdleTD.Core;

namespace IdleTD.Enemies
{
    /// <summary>
    /// A* search node wrapping a GridCell.
    /// Tracks cost values and parent for path reconstruction.
    /// </summary>
    public class PathNode
    {
        public GridCell Cell { get; }
        public int X => Cell.X;
        public int Y => Cell.Y;

        /// <summary>
        /// Cost from start node to this node.
        /// </summary>
        public float GCost { get; set; }

        /// <summary>
        /// Heuristic estimated cost from this node to the goal.
        /// </summary>
        public float HCost { get; set; }

        /// <summary>
        /// Total estimated cost (GCost + HCost).
        /// </summary>
        public float FCost => GCost + HCost;

        /// <summary>
        /// Parent node in the optimal path (for reconstruction).
        /// </summary>
        public PathNode Parent { get; set; }

        public PathNode(GridCell cell)
        {
            Cell = cell;
            GCost = float.MaxValue;
            HCost = 0f;
            Parent = null;
        }

        public void Reset()
        {
            GCost = float.MaxValue;
            HCost = 0f;
            Parent = null;
        }
    }
}
