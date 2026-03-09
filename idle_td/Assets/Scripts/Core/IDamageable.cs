using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Interface for any entity that can receive damage.
    /// Implemented by EnemyBase. Used by tower targeting and projectiles
    /// to deal damage without a direct Towers→Enemies assembly dependency.
    /// </summary>
    public interface IDamageable
    {
        int EntityId { get; }
        bool IsAlive { get; }
        Transform Transform { get; }
        void TakeDamage(double damage);
    }
}
